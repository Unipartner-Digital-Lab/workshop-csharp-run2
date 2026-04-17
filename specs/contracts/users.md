# API Contract: Users (Admin)

**Base path**: `/api/users`
**Authorization**: `Administrator` role required for all endpoints

## GET /api/users

List all users with optional search.

**Query parameters**:

| Param | Type | Description |
| ----- | ---- | ----------- |
| search | string | Filter by name or email (contains, case-insensitive) |
| role | string | Filter by role (Student, Teacher, Manager, Administrator) |
| page | int | Page number (default: 1) |
| pageSize | int | Items per page (default: 20, max: 100) |

**Responses**:

| Status | Body | Condition |
| ------ | ---- | --------- |
| 200 OK | `{ "items": [...], "totalCount": 42, "page": 1, "pageSize": 20 }` | Success |
| 401 Unauthorized | | No token |
| 403 Forbidden | | Not Administrator role |

**Item shape**:
```json
{
  "id": 1,
  "name": "Jane Doe",
  "email": "jane@example.com",
  "role": "Student",
  "isActive": true,
  "createdAt": "2025-07-20T10:00:00Z"
}
```

---

## GET /api/users/{id}

Get a single user by ID.

**Responses**:

| Status | Body | Condition |
| ------ | ---- | --------- |
| 200 OK | User object (same shape as list item) | Success |
| 401 Unauthorized | | No token |
| 403 Forbidden | | Not Administrator role |
| 404 Not Found | | User ID does not exist |

---

## PUT /api/users/{id}/role

Update a user's role.

**Request body**:
```json
{
  "role": "Teacher"
}
```

**Responses**:

| Status | Body | Condition |
| ------ | ---- | --------- |
| 200 OK | Updated user object | Success |
| 400 Bad Request | | Invalid role value |
| 401 Unauthorized | | No token |
| 403 Forbidden | | Not Administrator role |
| 404 Not Found | | User ID does not exist |

---

## PUT /api/users/{id}/deactivate

Deactivate a user account (soft delete).

**Responses**:

| Status | Body | Condition |
| ------ | ---- | --------- |
| 200 OK | Updated user object with `isActive: false` | Success |
| 401 Unauthorized | | No token |
| 403 Forbidden | | Not Administrator role |
| 404 Not Found | | User ID does not exist |
