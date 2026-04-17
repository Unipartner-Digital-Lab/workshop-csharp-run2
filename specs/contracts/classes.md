# API Contract: Classes

**Base path**: `/api/classes`  
**Status**: Planned — not yet implemented  
**Authorization**: Varies by operation (see below)

## GET /api/classes

List all classes with optional search and filtering.

**Authorization**: Any authenticated user

**Query parameters**:

| Param | Type | Description |
| ----- | ---- | ----------- |
| search | string | Filter by class name, course name, or teacher name (contains, case-insensitive) |
| courseId | int | Filter by course |
| teacherId | int | Filter by teacher |
| page | int | Page number (default: 1) |
| pageSize | int | Items per page (default: 20, max: 100) |

**Responses**:

| Status | Body | Condition |
| ------ | ---- | --------- |
| 200 OK | `{ "items": [...], "totalCount": 5, "page": 1, "pageSize": 20 }` | Success |
| 401 Unauthorized | | No token |

**Item shape**:
```json
{
  "id": 1,
  "name": "Spring 2025 - Section A",
  "courseId": 1,
  "courseName": "Introduction to Programming",
  "teacherId": 3,
  "teacherName": "Prof. Smith",
  "schedule": "Mon/Wed 9:00-10:30",
  "location": "Room 101",
  "maxCapacity": 30,
  "enrolledCount": 15,
  "createdAt": "2025-07-20T10:00:00Z"
}
```

---

## GET /api/classes/{id}

Get a single class by ID with full details.

**Authorization**: Any authenticated user

**Responses**:

| Status | Body | Condition |
| ------ | ---- | --------- |
| 200 OK | Class object (same shape as list item) | Success |
| 401 Unauthorized | | No token |
| 404 Not Found | | Class ID does not exist |

---

## POST /api/classes

Create a new class for a course.

**Authorization**: `Manager` or `Administrator` role

**Request body**:
```json
{
  "name": "string (required, max 200)",
  "courseId": "int (required, must reference existing course)",
  "teacherId": "int (required, must reference user with Teacher role)",
  "schedule": "string (required, max 500)",
  "location": "string (required, max 200)",
  "maxCapacity": "int (required, min 1)"
}
```

**Responses**:

| Status | Body | Condition |
| ------ | ---- | --------- |
| 201 Created | Created class object | Success |
| 400 Bad Request | Validation errors | Invalid input, non-existent course/teacher, teacher not in Teacher role |
| 401 Unauthorized | | No token |
| 403 Forbidden | | Not Manager/Administrator role |

---

## PUT /api/classes/{id}

Update an existing class.

**Authorization**: `Manager` or `Administrator` role

**Request body**: Same as POST

**Responses**:

| Status | Body | Condition |
| ------ | ---- | --------- |
| 200 OK | Updated class object | Success |
| 400 Bad Request | Validation errors | Invalid input |
| 401 Unauthorized | | No token |
| 403 Forbidden | | Not Manager/Administrator role |
| 404 Not Found | | Class ID does not exist |

---

## DELETE /api/classes/{id}

Delete a class. Fails if class has active enrollments.

**Authorization**: `Manager` or `Administrator` role

**Responses**:

| Status | Body | Condition |
| ------ | ---- | --------- |
| 204 No Content | | Success |
| 401 Unauthorized | | No token |
| 403 Forbidden | | Not Manager/Administrator role |
| 404 Not Found | | Class ID does not exist |
| 409 Conflict | | Class has active enrollments |
