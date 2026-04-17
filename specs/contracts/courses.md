# API Contract: Courses

**Base path**: `/api/courses`  
**Status**: Planned — not yet implemented  
**Authorization**: Varies by operation (see below)

## GET /api/courses

List all courses with optional search.

**Authorization**: Any authenticated user

**Query parameters**:

| Param | Type | Description |
| ----- | ---- | ----------- |
| search | string | Filter by name or description (contains, case-insensitive) |
| page | int | Page number (default: 1) |
| pageSize | int | Items per page (default: 20, max: 100) |

**Responses**:

| Status | Body | Condition |
| ------ | ---- | --------- |
| 200 OK | `{ "items": [...], "totalCount": 3, "page": 1, "pageSize": 20 }` | Success |
| 401 Unauthorized | | No token |

**Item shape**:
```json
{
  "id": 1,
  "name": "Introduction to Programming",
  "description": "Learn the basics of programming...",
  "durationHours": 40,
  "createdAt": "2025-07-20T10:00:00Z"
}
```

---

## GET /api/courses/{id}

Get a single course by ID.

**Authorization**: Any authenticated user

**Responses**:

| Status | Body | Condition |
| ------ | ---- | --------- |
| 200 OK | Course object (same shape as list item) | Success |
| 401 Unauthorized | | No token |
| 404 Not Found | | Course ID does not exist |

---

## POST /api/courses

Create a new course.

**Authorization**: `Manager` or `Administrator` role

**Request body**:
```json
{
  "name": "string (required, max 200)",
  "description": "string (optional, max 2000)",
  "durationHours": "int (required, min 1)"
}
```

**Responses**:

| Status | Body | Condition |
| ------ | ---- | --------- |
| 201 Created | Created course object | Success |
| 400 Bad Request | Validation errors | Invalid input |
| 401 Unauthorized | | No token |
| 403 Forbidden | | Not Manager/Administrator role |
| 409 Conflict | | Course name already exists |

---

## PUT /api/courses/{id}

Update an existing course.

**Authorization**: `Manager` or `Administrator` role

**Request body**: Same as POST (all fields required for full update)

**Responses**:

| Status | Body | Condition |
| ------ | ---- | --------- |
| 200 OK | Updated course object | Success |
| 400 Bad Request | Validation errors | Invalid input |
| 401 Unauthorized | | No token |
| 403 Forbidden | | Not Manager/Administrator role |
| 404 Not Found | | Course ID does not exist |

---

## DELETE /api/courses/{id}

Delete a course. Fails if course has classes.

**Authorization**: `Manager` or `Administrator` role

**Responses**:

| Status | Body | Condition |
| ------ | ---- | --------- |
| 204 No Content | | Success |
| 401 Unauthorized | | No token |
| 403 Forbidden | | Not Manager/Administrator role |
| 404 Not Found | | Course ID does not exist |
| 409 Conflict | | Course has associated classes |
