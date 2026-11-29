# API guide

Base URL: `http://localhost:8080`. The interactive reference is at `/docs` and the OpenAPI document at `/openapi/v1.json`.

![Interactive API reference](images/api-reference.png)

## Endpoints

| Method | Path | Who | Success |
|---|---|---|---|
| `POST` | `/auth/register` | anyone | `201` |
| `POST` | `/auth/login` | anyone | `200` |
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
| `403` | `FORBIDDEN` | The role may not do this |
| `404` | `CLASS_NOT_FOUND` | Unknown class |
| `404` | `HOLD_NOT_FOUND` | Unknown hold, or a hold of another student |
| `404` | `STUDENT_NOT_FOUND` | Unknown student, or no confirmed admission yet |
| `404` | `TEACHER_NOT_FOUND` | Unknown teacher |
| `409` | `EMAIL_TAKEN` | The email already has an account |
| `409` | `STUDENT_ID_TAKEN` | The birth registration number already has an account |
| `409` | `CLASS_FULL` | No seat left |
| `409` | `ALREADY_APPLIED` | The student already has an active hold for the class |
| `409` | `HOLD_EXPIRED` | The hold ran out |
| `409` | `HOLD_CANCELLED` | The hold was cancelled |
| `409` | `HOLD_ALREADY_CONFIRMED` | A confirmed hold cannot be cancelled |
| `429` | `RATE_LIMITED` | Too many applications or sign-in attempts, see the `Retry-After` header |
| `500` | `INTERNAL_ERROR` | Unexpected failure |
