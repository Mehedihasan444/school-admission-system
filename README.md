# School Management System

[![CI](https://github.com/Mehedihasan444/school-admission-system/actions/workflows/ci.yml/badge.svg)](https://github.com/Mehedihasan444/school-admission-system/actions/workflows/ci.yml)

A web app for running a school: admission, student and teacher records, routine, attendance, exams, fees and notices. Admins, teachers and students each get their own view, in Bangla.

It started as a first-come, first-served admission system that never sells the same seat twice. Applying **holds** a seat for a limited time and paying the fee **confirms** it. If the fee is not paid in time, the hold **expires** and the seat goes back to the next student.

![Admin dashboard](docs/images/dashboard.png)

![Sign-in page](docs/images/login.png)

![Class list with live seat counts and a running application](docs/images/app.png)

![Admin view of the student list](docs/images/students.png)

![Weekly routine of a section](docs/images/routine.png)

![Attendance sheet of a teacher](docs/images/attendance.png)

![Marks entry of a subject teacher](docs/images/marks.png)

![Fees and payments of a class](docs/images/fees.png)

## Highlights

- **No overbooking.** Seat limits are enforced with PostgreSQL row locks, so they hold across several API processes. A test fires 200 parallel applications at 50 seats and expects exactly 50 to succeed.
- **Holds expire on their own.** Overdue holds count as expired in every query. A background worker only tidies up the rows.
- **Accounts and roles.** Admins, teachers and students sign in with short-lived JWTs and rotating refresh tokens. Each endpoint checks the role.
- **Student and teacher records.** A confirmed admission creates the student profile in the same transaction. Admins search and edit records, teachers can look students up.
- **Sections, subjects and routine.** Admins split a class into sections, assign subject teachers and build the weekly routine. The database itself rejects two periods at the same time for a section or a teacher.
- **Attendance.** Teachers mark the sections in their own routine and can correct a day later. Students see their own record.
- **Exams and results.** Subject teachers enter marks, admins publish. Grades follow the five-point GPA scale used in Bangladesh, and published marks are locked.
- **Fees.** Admins charge a class, record payments with receipt numbers and void mistakes without losing the record. Students see what they owe.
- **Notices and dashboard.** Admins post notices to everyone, teachers or students, and see students, seats, attendance and fees at a glance.
- **Works on phones.** The sidebar becomes a menu and wide tables become cards. Every page has its own address, so reload and Back work.
- **Live UI.** Seat counts refresh by polling, and the countdown follows the server clock rather than the browser clock.
- **Documented API.** OpenAPI document plus an interactive reference at `/docs`.
- **Operations basics.** Request IDs in logs, rate limiting, health checks and non-root API container.
- **Tested on the real database.** Integration tests run against PostgreSQL in Testcontainers.

## Tech stack

| Layer | Technology |
|---|---|
| Backend | C#, .NET 10, ASP.NET Core Minimal APIs, Entity Framework Core 10 |
| Database | PostgreSQL 16 |
| Frontend | React 19, TypeScript, Vite, React Router, TanStack Query, Tailwind CSS, shadcn/ui |
| Testing | xUnit, Testcontainers, Vitest, React Testing Library |
| Delivery | Docker Compose, GitHub Actions |

## Quick start

You only need Docker with the Compose plugin.

```bash
docker compose up --build
```

| Service | URL |
|---|---|
| Web app | http://localhost:3000 |
| API reference | http://localhost:8080/docs |
| Health check | http://localhost:8080/health |

The sign-in page has a demo button for the admin, the teacher and the student. Each opens with sample data, no account needed.

An empty database is also filled with four sample classes. To try admission yourself, open a student account with any 17-digit birth registration number, apply for a class, then pay or let the hold run out.

An admin account is created on first start. Sign in with `admin@school.example` and `admin-local-password` to add classes and teacher accounts.

To see a hold expire quickly:

```bash
HOLD_DURATION_SECONDS=15 docker compose up --build
```

To run a second API process on port 8081 against the same database:

```bash
docker compose --profile multi up --build
```

Data is kept in the `pgdata` volume. `docker compose down -v` deletes it.

## Documentation

- [Architecture](docs/architecture.md): structure, data model, the concurrency design and its trade-offs
- [API guide](docs/api.md): endpoints, error codes and example requests

## Configuration

Set these in the shell or in a `.env` file next to `docker-compose.yml`. The sign-in defaults are public, so change all three before anyone else can reach the app.

| Variable | Default | Purpose |
|---|---|---|
| `HOLD_DURATION_SECONDS` | `600` | How long a seat is held |
| `AUTH_SIGNING_KEY` | local development key | Signs access tokens, at least 32 characters |
| `ADMIN_EMAIL` | `admin@school.example` | First admin account |
| `ADMIN_PASSWORD` | `admin-local-password` | Password for a newly created admin account |
| `DEMO_ACCOUNTS` | `true` | Demo buttons on the sign-in page, with sample data. Anyone can use the demo admin to change records, so set this to `false` where real data is kept |
| `SEED_DEMO_DATA` | `true` | Add sample classes to an empty database |
| `CORS_ALLOWED_ORIGINS` | `http://localhost:3000` | Comma-separated frontend origins |
| `API_BASE_URL` | `http://localhost:8080` | API address used by the browser |
| `ConnectionStrings__Default` | local database | PostgreSQL connection string |

The API also reads these from its own environment. Compose does not pass them through by default.

| Variable | Default | Purpose |
|---|---|---|
| `Auth__AccessTokenMinutes` | `15` | Lifetime of an access token |
| `Auth__RefreshTokenDays` | `7` | How long a user stays signed in without visiting |
| `Auth__RateLimitPermits` | `20` | Sign-in and registration attempts per IP per window |
| `Auth__RateLimitWindowSeconds` | `60` | Length of that window |
| `Admission__ExpirySweepSeconds` | `5` | How often overdue holds are cleaned up |
| `Admission__ExpiryWorkerEnabled` | `true` | Turn the cleanup worker on or off |
| `Admission__ApplyRateLimitPermits` | `10` | Applications allowed per student per window |
| `Admission__ApplyRateLimitWindowSeconds` | `10` | Length of the rate limit window |

## Tests

```bash
cd backend && dotnet test        # needs Docker for Testcontainers
cd frontend && pnpm install && pnpm test
```

CI also checks formatting, lint and types, builds both images and starts the full stack.

## Project structure

```
backend/
  src/Admission.Api/
    Domain/                      entities and pure rules
    Features/                    Auth, Classes, Holds, Students, Teachers,
                                 Sections, Subjects, Routine, Attendance, Exams, Fees,
                                 Notices, Dashboard
    Infrastructure/Persistence/  EF Core, migrations, demo data
    Shared/                      access rules, errors, logging, rate limiting, API docs
  tests/Admission.Tests/
frontend/src/
  features/                      auth, classes, holds, students, teachers,
                                 sections, subjects, routine, attendance, exams, fees,
                                 notices, dashboard
  shared/                        API client, Bangla text, hooks
  components/ui/                 shadcn/ui primitives
```

## Known limits

- Emails and birth registration numbers are not verified, and there is no password reset yet.
- Behind a proxy that ends HTTPS, forwarded headers must be configured so the refresh cookie is marked `Secure`.
- Online payment is simulated. Confirming a hold means the admission fee was paid, and other fees are recorded by the office.
- There is one school year. Moving students up a class is not covered yet.
