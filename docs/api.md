# API guide

Base URL: `http://localhost:8080`. The interactive reference is at `/docs` and the OpenAPI document at `/openapi/v1.json`.

![Interactive API reference](images/api-reference.png)

## Endpoints

| Method | Path | Student header | Success |
|---|---|---|---|
| `POST` | `/classes` | no | `201` |
| `GET` | `/classes` | no | `200` |
| `GET` | `/classes/{classId}` | no | `200` |
| `POST` | `/classes/{classId}/holds` | yes | `201` |
| `GET` | `/holds/{holdId}` | no | `200` |
| `POST` | `/holds/{holdId}/confirm` | yes | `200` |
| `DELETE` | `/holds/{holdId}` | yes | `204` |
| `GET` | `/me/holds` | yes | `200` |

The student header is `X-Student-Id`, a 17-digit birth registration number. Times are UTC in ISO 8601.

## Example

Create a class:

```bash
curl -X POST http://localhost:8080/classes \
  -H "Content-Type: application/json" \
  -d '{"name": "Class 6 - Morning Shift", "totalSeats": 60}'
```

Apply for it, using the `id` from the response:

```bash
curl -X POST http://localhost:8080/classes/{classId}/holds \
  -H "X-Student-Id: 20151234567890123"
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
  -H "X-Student-Id: 20151234567890123"
```

## Errors

Every error has the same shape. `code` is stable and meant for programs. `message` is usually Bangla text for people; validation errors name the field in English.

```json
{ "error": { "code": "CLASS_FULL", "message": "..." } }
```

| Status | Code | When |
|---|---|---|
| `400` | `VALIDATION_ERROR` | Missing or invalid request data |
| `400` | `INVALID_STUDENT_ID` | Header missing or not 17 digits |
| `404` | `CLASS_NOT_FOUND` | Unknown class |
| `404` | `HOLD_NOT_FOUND` | Unknown hold, or a hold of another student |
| `409` | `CLASS_FULL` | No seat left |
| `409` | `ALREADY_APPLIED` | The student already has an active hold for the class |
| `409` | `HOLD_EXPIRED` | The hold ran out |
| `409` | `HOLD_CANCELLED` | The hold was cancelled |
| `409` | `HOLD_ALREADY_CONFIRMED` | A confirmed hold cannot be cancelled |
| `429` | `RATE_LIMITED` | Too many applications, see the `Retry-After` header |
| `500` | `INTERNAL_ERROR` | Unexpected failure |
