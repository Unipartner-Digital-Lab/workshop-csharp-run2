# API Contract: Authentication

**Base path**: `/api/auth`
**Authorization**: None (public endpoints)

## POST /api/auth/register

Register a new user account. Default role is Student.

**Request body**:
```json
{
  "name": "string (required, max 200)",
  "email": "string (required, valid email, max 256)",
  "password": "string (required, min 6)"
}
```

**Responses**:

| Status | Body | Condition |
| ------ | ---- | --------- |
| 201 Created | `{ "id": 1, "name": "...", "email": "...", "role": "Student" }` | Success |
| 400 Bad Request | `{ "error": "Validation failed", "errors": { "field": ["message"] } }` | Validation failure |
| 409 Conflict | `{ "error": "Email already registered" }` | Duplicate email |

---

## POST /api/auth/login

Authenticate and receive a JWT token.

**Request body**:
```json
{
  "email": "string (required)",
  "password": "string (required)"
}
```

**Responses**:

| Status | Body | Condition |
| ------ | ---- | --------- |
| 200 OK | `{ "token": "eyJ...", "expiresAt": "2025-07-21T..." }` | Success |
| 401 Unauthorized | `{ "error": "Invalid credentials" }` | Wrong email/password or inactive user |
