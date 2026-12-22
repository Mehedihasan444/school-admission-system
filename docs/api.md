# API guide

Base URL: `http://localhost:8080`. The interactive reference is at `/docs` and the OpenAPI document at `/openapi/v1.json`.

![Interactive API reference](images/api-reference.png)

## Endpoints

| Method | Path | Who | Success |
|---|---|---|---|
| `POST` | `/auth/register` | anyone | `201` |
| `POST` | `/auth/login` | anyone | `200` |
| `GET` | `/auth/demo` | anyone | `200` |
| `POST` | `/auth/demo` | anyone, if the demo is on | `200` |
| `POST` | `/auth/refresh` | refresh cookie | `200` |
| `POST` | `/auth/logout` | anyone | `204` |
| `GET` | `/auth/me` | signed in | `200` |
| `POST` | `/users` | admin | `201` |
| `POST` | `/classes` | admin | `201` |
| `GET` | `/classes` | anyone | `200` |
| `GET` | `/classes/{classId}` | anyone | `200` |
| `POST` | `/classes/{classId}/holds` | student | `201` |
| `GET` | `/holds/{holdId}` | anyone | `200` |
| `POST` | `/holds/{holdId}/confirm` | student | `200` |
| `DELETE` | `/holds/{holdId}` | student | `204` |
| `GET` | `/me/holds` | student | `200` |
| `GET` | `/students` | admin, teacher | `200` |
| `GET` | `/students/{id}` | admin, teacher | `200` |
| `PUT` | `/students/{id}` | admin | `200` |
| `GET` | `/me/student` | student | `200` |
| `GET` | `/teachers` | admin | `200` |
| `GET` | `/teachers/{id}` | admin | `200` |
| `PUT` | `/teachers/{id}` | admin | `200` |
| `GET` | `/me/teacher` | teacher | `200` |
| `GET` | `/classes/{id}/sections` | admin, teacher | `200` |
| `POST` | `/classes/{id}/sections` | admin | `201` |
| `PUT` | `/sections/{id}` | admin | `200` |
| `DELETE` | `/sections/{id}` | admin | `204` |
| `GET` | `/classes/{id}/students` | admin, teacher | `200` |
| `PUT` | `/sections/{id}/students/{studentId}` | admin | `204` |
| `DELETE` | `/sections/{id}/students/{studentId}` | admin | `204` |
| `GET` | `/classes/{id}/subjects` | admin, teacher | `200` |
| `POST` | `/classes/{id}/subjects` | admin | `201` |
| `PUT` | `/subjects/{id}` | admin | `200` |
| `DELETE` | `/subjects/{id}` | admin | `204` |
| `GET` | `/sections/{id}/routine` | admin, teacher | `200` |
| `POST` | `/sections/{id}/routine` | admin | `201` |
| `DELETE` | `/routine/{periodId}` | admin | `204` |
| `GET` | `/me/routine` | signed in | `200` |
| `GET` | `/me/sections` | teacher | `200` |
| `GET` | `/sections/{id}/attendance/{date}` | admin, teacher of the section | `200` |
| `PUT` | `/sections/{id}/attendance/{date}` | admin, teacher of the section | `204` |
| `GET` | `/me/attendance` | student | `200` |
| `GET` | `/me/subjects` | teacher | `200` |
| `GET` | `/classes/{id}/exams` | admin, teacher | `200` |
| `POST` | `/classes/{id}/exams` | admin | `201` |
| `DELETE` | `/exams/{id}` | admin | `204` |
| `PUT` | `/exams/{id}/publication` | admin | `204` |
| `DELETE` | `/exams/{id}/publication` | admin | `204` |
| `GET` | `/exams/{id}/subjects/{subjectId}/marks` | admin, teacher of the subject | `200` |
| `PUT` | `/exams/{id}/subjects/{subjectId}/marks` | admin, teacher of the subject | `204` |
| `GET` | `/exams/{id}/results` | admin, teacher | `200` |
| `GET` | `/me/results` | student | `200` |
| `GET` | `/classes/{id}/fees` | admin | `200` |
| `POST` | `/classes/{id}/fees` | admin | `201` |
| `DELETE` | `/fees/{id}` | admin | `204` |
| `GET` | `/fees/{id}/students` | admin | `200` |
| `POST` | `/fees/{id}/payments` | admin | `201` |
| `DELETE` | `/payments/{receiptNo}` | admin | `204` |
| `GET` | `/me/fees` | student | `200` |
| `GET` | `/notices` | signed in | `200` |
| `POST` | `/notices` | admin | `201` |
| `DELETE` | `/notices/{id}` | admin | `204` |
| `GET` | `/dashboard` | admin | `200` |

Times are UTC in ISO 8601.

## Signing in

Registering or logging in returns an access token and sets the refresh token as an `HttpOnly` cookie. Send the access token as `Authorization: Bearer <token>`. When it expires, call `/auth/refresh` with the cookie. A refresh token works once, and each refresh sets a new one.

`/auth/register` always creates a student. Admins create `TEACHER` and `ADMIN` accounts with `POST /users`.

## Example

Open a student account:

```bash
curl -X POST http://localhost:8080/auth/register \
  -H "Content-Type: application/json" \
  -d '{"fullName": "Rahim Uddin", "email": "rahim@example.com", "password": "choose-a-password", "studentId": "20151234567890123"}'
```

Apply for a class, using the `accessToken` from the response and an `id` from `GET /classes`:

```bash
curl -X POST http://localhost:8080/classes/{classId}/holds \
  -H "Authorization: Bearer $TOKEN"
```

```json
{
  "holdId": "01a29d9e-f488-7dfe-bb16-02d1197f0530",
  "classId": "01a29d9d-391d-791b-bc65-7241126384c6",
  "studentId": "20151234567890123",
  "status": "HELD",
  "expiresAt": "2026-12-22T12:09:29Z"
}
```

Pay the fee before `expiresAt`:

```bash
curl -X POST http://localhost:8080/holds/{holdId}/confirm \
  -H "Authorization: Bearer $TOKEN"
```

## Lists

`/students` and `/teachers` return one page at a time:

```json
{ "items": [], "total": 45, "page": 1, "pageSize": 20 }
```

| Query | Applies to | Meaning |
|---|---|---|
| `search` | both | Part of a name or email. For students also part of the birth registration number |
| `classId` | students | Only students admitted to this class |
| `page`, `pageSize` | both | Defaults are 1 and 20, `pageSize` is at most 100 |

`PUT` replaces all editable fields, so a field that is left out is cleared.

## Routine

A period belongs to a section and a subject. The teacher comes from the subject.

```json
{ "subjectId": "01a29d9d-391d-791b-bc65-7241126384c6", "day": "SUNDAY", "startsAt": "09:00:00", "endsAt": "09:45:00" }
```

Times are local school times in whole minutes. A period may start at the minute another one ends. `/me/routine` returns the periods a teacher gives, or those of the sections a student is in.

## Attendance

```json
{ "entries": [{ "studentId": "01a29d9e-f488-7dfe-bb16-02d1197f0530", "status": "PRESENT" }] }
```

`status` is `PRESENT`, `LATE` or `ABSENT`. The date is written as `2026-12-22` and cannot be in the future. Students that are left out keep the status they had.

## Exams and marks

Create an exam with `{ "name": "Half yearly", "heldOn": "2026-12-01", "fullMarks": 100 }`. The full marks apply to every subject. Enter marks like this:

```json
{ "entries": [{ "studentId": "01a29d9e-f488-7dfe-bb16-02d1197f0530", "score": 72.5 }] }
```

A student who missed the exam gets `0`. Results are visible to students after publishing, which needs a mark for every student in every subject.

## Fees

Create a fee with `{ "title": "January tuition", "amount": 1500.50, "dueOn": "2027-01-10" }`. It applies to every student admitted to the class. Record a payment with `{ "studentId": "..." }`; the response has the `receiptNo` and `paidAt`. Payments are always for the full amount and are recorded by the office; there is no online payment.

## Notices

```json
{ "title": "Winter holiday", "body": "School is closed until 31 December.", "audience": "EVERYONE" }
```

`audience` is `EVERYONE`, `TEACHERS` or `STUDENTS`. The list returns the latest 50 notices meant for the signed-in user; admins get all of them.

## Errors

Every error has the same shape. `code` is stable and meant for programs. `message` is usually Bangla text for people; validation errors name the field in English.

```json
{ "error": { "code": "CLASS_FULL", "message": "..." } }
```

| Status | Code | When |
|---|---|---|
| `400` | `VALIDATION_ERROR` | Missing or invalid request data |
| `400` | `INVALID_STUDENT_ID` | Birth registration number is not 17 digits |
| `401` | `UNAUTHENTICATED` | Not signed in, or the token has expired |
| `401` | `INVALID_CREDENTIALS` | Wrong email or password |
| `404` | `DEMO_NOT_AVAILABLE` | The demo is off or has no account for this role |
| `403` | `FORBIDDEN` | The role may not do this |
| `403` | `NOT_YOUR_SECTION` | The teacher has no period in this section |
| `404` | `CLASS_NOT_FOUND` | Unknown class |
| `404` | `HOLD_NOT_FOUND` | Unknown hold, or a hold of another student |
| `404` | `STUDENT_NOT_FOUND` | Unknown student, or no confirmed admission yet |
| `404` | `TEACHER_NOT_FOUND` | Unknown teacher |
| `404` | `SECTION_NOT_FOUND` | Unknown section |
| `404` | `SUBJECT_NOT_FOUND` | Unknown subject, or a subject of another class |
| `404` | `PERIOD_NOT_FOUND` | Unknown period |
| `409` | `EMAIL_TAKEN` | The email already has an account |
| `409` | `STUDENT_ID_TAKEN` | The birth registration number already has an account |
| `409` | `CLASS_FULL` | No seat left |
| `409` | `ALREADY_APPLIED` | The student already has an active hold for the class |
| `409` | `HOLD_EXPIRED` | The hold ran out |
| `409` | `HOLD_CANCELLED` | The hold was cancelled |
| `409` | `HOLD_ALREADY_CONFIRMED` | A confirmed hold cannot be cancelled |
| `409` | `SECTION_NAME_TAKEN` | The class already has a section with this name |
| `409` | `SECTION_IN_USE` | The section still has students, periods or attendance |
| `409` | `STUDENT_NOT_IN_SECTION` | A student in the list is not in this section now |
| `409` | `STUDENT_NOT_IN_CLASS` | The student is not admitted to the class of the section |
| `409` | `SUBJECT_NAME_TAKEN` | The class already has a subject with this name |
| `409` | `SUBJECT_IN_USE` | The subject has periods or marks, so it cannot be deleted, or left without a teacher while it has periods |
| `409` | `SUBJECT_HAS_NO_TEACHER` | Choose a teacher before adding the subject to a routine |
| `409` | `SECTION_BUSY` | The section has another period at that time |
| `409` | `TEACHER_BUSY` | The teacher has another period at that time |
| `403` | `NOT_YOUR_SUBJECT` | The subject belongs to another teacher |
| `404` | `EXAM_NOT_FOUND` | Unknown exam |
| `409` | `EXAM_NAME_TAKEN` | The class already has an exam with this name |
| `409` | `EXAM_HAS_MARKS` | An exam with marks cannot be deleted |
| `409` | `EXAM_PUBLISHED` | Marks are locked while the results are published |
| `409` | `EXAM_NOT_PUBLISHED` | Results are not available yet |
| `409` | `MARKS_INCOMPLETE` | Some student has no mark in some subject |
| `404` | `FEE_NOT_FOUND` | Unknown fee |
| `404` | `PAYMENT_NOT_FOUND` | Unknown receipt, or already voided |
| `409` | `FEE_TITLE_TAKEN` | The class already has a fee with this title |
| `409` | `FEE_HAS_PAYMENTS` | A fee with payment records cannot be deleted |
| `409` | `FEE_ALREADY_PAID` | The student has already paid this fee |
| `404` | `NOTICE_NOT_FOUND` | Unknown notice |
| `429` | `RATE_LIMITED` | Too many applications or sign-in attempts, see the `Retry-After` header |
| `500` | `INTERNAL_ERROR` | Unexpected failure |
