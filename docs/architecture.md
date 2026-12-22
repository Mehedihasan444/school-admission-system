# Architecture

```mermaid
flowchart LR
  B[Browser<br/>React] -->|REST, polling| A1[API process 1]
  B -.-> A2[API process 2<br/>optional]
  A1 --> P[(PostgreSQL)]
  A2 --> P
  A1 --- W1[Expiry worker]
  A2 --- W2[Expiry worker]
```

The API keeps no seat state in memory. Any number of processes can run against one database.

## Code structure

Code is grouped by feature. The features (`Auth`, `Classes`, `Holds`, `Students`, `Teachers`, `Sections`, `Subjects`, `Routine`, `Attendance`, `Exams`, `Fees`, `Notices`, `Dashboard`) do not reference each other; what they share lives in `Domain` or `Shared`.

A request passes through three steps:

1. The **endpoint** reads the request and calls one handler.
2. The **handler** or query service applies the rules and talks to the database.
3. Rule violations are thrown as `AppException` and turned into one error format by `GlobalExceptionHandler`.

`Domain` has no dependency on EF Core or ASP.NET Core.

## Data model

```mermaid
erDiagram
  users ||--o{ refresh_tokens : has
  users ||--o| student_profiles : has
  users ||--o| teacher_profiles : has
  classes ||--o{ holds : has
  classes ||--o{ sections : has
  classes ||--o{ subjects : has
  sections ||--o{ section_students : has
  student_profiles ||--o{ section_students : in
  teacher_profiles |o--o{ subjects : teaches
  sections ||--o{ routine_periods : has
  subjects ||--o{ routine_periods : has
  teacher_profiles ||--o{ routine_periods : gives
  sections ||--o{ attendance_records : has
  student_profiles ||--o{ attendance_records : has
  classes ||--o{ exams : has
  exams ||--o{ exam_marks : has
  subjects ||--o{ exam_marks : in
  student_profiles ||--o{ exam_marks : gets
  classes ||--o{ fees : charges
  fees ||--o{ fee_payments : has
  student_profiles ||--o{ fee_payments : pays
  users ||--o{ notices : posts
  users {
    uuid id PK
    text email UK
    text password_hash
    text full_name
    text role "ADMIN, TEACHER, STUDENT"
    char student_id UK "students only"
    timestamptz created_at
  }
  student_profiles {
    uuid user_id PK, FK
    date date_of_birth
    text guardian_name
    text guardian_phone
    text address
    timestamptz admitted_at
  }
  teacher_profiles {
    uuid user_id PK, FK
    text phone
    text subject
    date joined_on
  }
  exams {
    uuid id PK
    uuid class_id FK
    text name "unique in the class"
    date held_on
    int full_marks
    timestamptz published_at "null until published"
  }
  exam_marks {
    uuid exam_id PK, FK
    uuid subject_id PK, FK
    uuid student_user_id PK, FK
    numeric score
    uuid entered_by_user_id FK
    timestamptz entered_at
  }
  fees {
    uuid id PK
    uuid class_id FK
    text title "unique in the class"
    numeric amount
    date due_on
  }
  fee_payments {
    uuid id PK
    bigint receipt_no "unique"
    uuid fee_id FK
    uuid student_user_id FK
    uuid received_by_user_id FK
    timestamptz paid_at
    timestamptz voided_at "null while valid"
    uuid voided_by_user_id FK
  }
  notices {
    uuid id PK
    text title
    text body
    text audience "EVERYONE, TEACHERS, STUDENTS"
    uuid posted_by_user_id FK
    timestamptz posted_at
  }
  refresh_tokens {
    uuid id PK
    uuid user_id FK
    char token_hash UK "SHA-256"
    timestamptz created_at
    timestamptz expires_at
  }
  classes {
    uuid id PK
    text name
    int total_seats
    timestamptz created_at
  }
  holds {
    uuid id PK
    uuid class_id FK
    char student_id "17 digits"
    text status
    timestamptz created_at
    timestamptz expires_at
    timestamptz confirmed_at
    timestamptz cancelled_at
  }
  sections {
    uuid id PK
    uuid class_id FK
    text name "unique in the class"
  }
  section_students {
    uuid class_id PK, FK
    uuid student_user_id PK, FK
    uuid section_id FK
  }
  subjects {
    uuid id PK
    uuid class_id FK
    text name "unique in the class"
    uuid teacher_user_id FK "optional"
  }
  routine_periods {
    uuid id PK
    uuid section_id FK
    uuid subject_id FK
    uuid teacher_user_id FK
    int day "0 is Sunday"
    time starts_at
    time ends_at
  }
  attendance_records {
    uuid section_id PK, FK
    date date PK
    uuid student_user_id PK, FK
    text status "PRESENT, LATE, ABSENT"
    uuid marked_by_user_id FK
    timestamptz marked_at
  }
```

`holds.student_id` holds the same number as `users.student_id`. There is no foreign key, because holds made before accounts existed have no user.

```mermaid
stateDiagram-v2
  [*] --> HELD: apply
  HELD --> CONFIRMED: pay in time
  HELD --> CANCELLED: cancel
  HELD --> EXPIRED: time runs out
```

`CONFIRMED`, `CANCELLED` and `EXPIRED` are final. After a cancelled or expired hold the student can apply again.

## Sign-in and roles

- **Access token.** A JWT that lasts 15 minutes and carries the user ID, role and, for students, the birth registration number. The web app keeps it in memory only.
- **Refresh token.** A random value in an `HttpOnly`, `SameSite=Strict` cookie. The database stores only its hash.
- **Demo accounts.** `POST /auth/demo` opens the demo account of a role without a password. The accounts have a random password that nobody knows, so with `DEMO_ACCOUNTS` off nobody can sign in to them. A session that is already open lasts until it goes unused for the refresh token's lifetime.
- **Rotation.** Refreshing deletes the old token and creates a new one in one transaction, so of several parallel calls with the same token only one succeeds. The web app uses a browser lock so that open tabs take turns.
- **Ownership.** The student number comes from the signed token, never from the request, so a student can only act on their own applications.
- **Passwords.** Hashed with the ASP.NET Core Identity hasher. An unknown email also costs one hash check, so response time does not reveal who has an account.

## Preventing overbooking

The rule is `held + confirmed <= total_seats`, whatever the load and however many API processes are running.

```mermaid
sequenceDiagram
  participant A as Request A
  participant DB as PostgreSQL
  participant B as Request B
  A->>DB: BEGIN, SELECT class FOR UPDATE
  B->>DB: BEGIN, SELECT class FOR UPDATE
  Note over B,DB: B waits for the row lock
  A->>DB: count active holds, 1 seat left
  A->>DB: INSERT hold, COMMIT
  DB-->>B: lock acquired
  B->>DB: count active holds, 0 seats left
  B->>DB: ROLLBACK, 409 CLASS_FULL
```

- **Row lock per class.** Applications for one class run one after another. Different classes do not block each other.
- **Clock is read after the lock.** A request may wait for the lock, and an older timestamp could treat an expired hold as active.
- **Partial unique index.** `(class_id, student_id) WHERE status IN ('HELD','CONFIRMED')` lets the database itself reject a second active application.
- **Confirm and cancel are single conditional updates.** `UPDATE ... WHERE status = 'HELD' AND expires_at > now` means only one of two competing requests can win. Confirming twice returns the same result.

## Student and teacher records

Confirming a hold and creating the student profile happen in one transaction, so there is never a paid admission without a profile. A student who is admitted to a second class keeps the same profile. The classes of a student are read from confirmed holds rather than stored again.

A teacher profile is created together with the teacher account.

## Sections and routine

- **One section per class.** The key of `section_students` is the class and the student, so moving a student replaces the old row.
- **No clashes.** Two exclusion constraints on `routine_periods` reject overlapping times on the same day, one for the section and one for the teacher. They use the `btree_gist` extension.
- **Teacher on each period.** The constraint needs the teacher in the same row, so the subject's teacher is copied there. Changing the teacher of a subject updates its periods in the same transaction and fails if the new teacher is busy.
- **One change at a time.** Adding a period or updating a subject takes an advisory lock. The constraints alone keep the data correct, but overlapping inserts could deadlock on them.

## Attendance

A teacher can open a section only if it is in their routine. A record keeps the section it was marked in, so moving a student does not change the past. The key is the section, the day and the student, so saving a day twice replaces the status instead of adding a row.

## Exams and results

- **Grades are calculated, not stored.** Only scores are in the database. `GradeRules` turns them into letters and points when results are read, so a corrected mark can never disagree with its grade.
- **GPA.** The average point of all subjects. Failing one subject fails the exam.
- **Publishing locks the marks.** Publishing takes the exam row `FOR UPDATE` and entering marks takes it `FOR SHARE`, so marks cannot change while the completeness check runs. To correct a published mark, an admin withdraws the results first.

## Fees

- **No double payment.** A partial unique index allows one payment per fee and student where `voided_at` is null, so two clerks cannot record the same payment twice.
- **Nothing is erased.** A mistake is voided with the time and the person, and the fee can then be paid again under a new receipt number. A fee with payment records cannot be deleted, and its amount cannot be edited.

## Dashboard

The numbers are counted from the tables on every request, so there are no totals to keep in step. Students admitted to two classes count once as students and twice as filled seats.

## Expiry

A `HELD` row whose `expires_at` has passed is treated as expired by every read and write, so a late or stopped worker cannot cause a wrong result. The worker updates those rows in bulk every few seconds.

## Decisions and trade-offs

| Decision | Reason | Cost |
|---|---|---|
| Row lock instead of an in-process lock | Works with several API processes | Applications for one class are serialised |
| Count seats from `holds` instead of storing a counter | A counter can drift from the real rows | One count query per read, backed by an index |
| Polling instead of WebSockets | Simple, stateless and enough for seat counts | Updates can be a few seconds late |
| `404` for another student's hold | A `403` would reveal that the hold exists | Harder to tell apart when debugging |
| Applications are rate limited per student, sign-in per IP | Many families can share one school or cafe IP | Each process counts separately |
| Role stored in the access token | No database read on every request | A role change takes effect after at most 15 minutes |
| Server time from the `Date` header for the countdown | Device clocks can be wrong | Accurate to about one second |

## Startup

On start the API waits for PostgreSQL, takes an advisory lock, applies migrations and, if enabled, adds sample classes to an empty database. With the demo on, it also adds the demo accounts and one class with a routine, attendance, marks, fees and notices, unless they are already there. It then creates the configured admin account if that email has none. The locks keep two processes that start together from doing this twice.

## Logging

Every response carries `X-Request-Id`, and the same value appears in the log lines of that request. A client can send its own value of up to 64 letters, digits, `-` or `_`. Hold events are logged with hold and class IDs, never with student IDs.
