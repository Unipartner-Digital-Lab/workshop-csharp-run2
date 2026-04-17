# API Contract: Enrollments

**Base path**: `/api/enrollments`  
**Status**: Planned — not yet implemented  
**Authorization**: Varies by operation (see below)

## GET /api/enrollments

List enrollments. Students see only their own; Managers/Admins see all.

**Authorization**: Any authenticated user

**Query parameters**:

| Param | Type | Description |
| ----- | ---- | ----------- |
| classId | int | Filter by class |
| studentId | int | Filter by student (Admin/Manager only) |
| status | string | Filter by status (Active, Dropped) |
| page | int | Page number (default: 1) |
| pageSize | int | Items per page (default: 20, max: 100) |

**Responses**:

| Status | Body | Condition |
| ------ | ---- | --------- |
| 200 OK | `{ "items": [...], "totalCount": 6, "page": 1, "pageSize": 20 }` | Success |
| 401 Unauthorized | | No token |

**Item shape**:
```json
{
  "id": 1,
  "classId": 1,
  "className": "Spring 2025 - Section A",
  "courseName": "Introduction to Programming",
  "studentId": 5,
  "studentName": "Alice Johnson",
  "enrolledAt": "2025-07-20T10:00:00Z",
  "status": "Active"
}
```

---

## GET /api/enrollments/{id}

Get a single enrollment by ID.

**Authorization**: The enrolled student (own enrollment), or `Manager`/`Administrator` role

**Responses**:

| Status | Body | Condition |
| ------ | ---- | --------- |
| 200 OK | Enrollment object | Success |
| 401 Unauthorized | | No token |
| 403 Forbidden | | Not the enrolled student or Manager/Admin |
| 404 Not Found | | Enrollment ID does not exist |

---

## POST /api/enrollments

Enroll the authenticated student in a class.

**Authorization**: `Student` role (enrolls themselves)

**Request body**:
```json
{
  "classId": "int (required, must reference existing class)"
}
```

**Responses**:

| Status | Body | Condition |
| ------ | ---- | --------- |
| 201 Created | Created enrollment object | Success |
| 400 Bad Request | `{ "error": "Class is at maximum capacity" }` | Class full |
| 401 Unauthorized | | No token |
| 403 Forbidden | | Not Student role |
| 404 Not Found | | Class ID does not exist |
| 409 Conflict | `{ "error": "Already enrolled in this class" }` | Duplicate enrollment |

---

## DELETE /api/enrollments/{id}

Drop an enrollment (sets status to Dropped).

**Authorization**: The enrolled student (own enrollment), or `Manager`/`Administrator` role

**Responses**:

| Status | Body | Condition |
| ------ | ---- | --------- |
| 200 OK | Updated enrollment with `status: "Dropped"` | Success |
| 401 Unauthorized | | No token |
| 403 Forbidden | | Not the enrolled student or Manager/Admin |
| 404 Not Found | | Enrollment ID does not exist |
| 400 Bad Request | `{ "error": "Enrollment already dropped" }` | Already dropped |
