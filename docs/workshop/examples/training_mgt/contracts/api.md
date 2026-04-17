# API Contract: Training Management App

**Feature**: 001-training-management-app  
**Created**: March 4, 2026  
**Base URL**: `/api/v1`  
**Content-Type**: `application/json`

## Overview

This document defines the REST API contract for the Training Management App. All endpoints return JSON responses and require authentication unless marked as public.

## Authentication

Session-based authentication using secure cookies. Session cookie is set on successful login.

### Endpoints

#### POST /api/v1/auth/register (Public)

Register a new user account. Users are assigned the `student` role by default.

**Request Body**:
```json
{
  "name": "string (required, max 100 chars)",
  "email": "string (required, valid email, max 255 chars)",
  "password": "string (required, min 8 chars)"
}
```

**Success Response** (201 Created):
```json
{
  "id": 1,
  "name": "John Doe",
  "email": "john@example.com",
  "role": "student",
  "created_at": "2026-03-04T10:30:00Z"
}
```

**Error Responses**:
- 400 Bad Request: Validation errors (missing fields, invalid email format)
- 409 Conflict: Email already exists

---

#### POST /api/v1/auth/login (Public)

Authenticate user and create session.

**Request Body**:
```json
{
  "email": "string (required)",
  "password": "string (required)"
}
```

**Success Response** (200 OK):
```json
{
  "id": 1,
  "name": "John Doe",
  "email": "john@example.com",
  "role": "student"
}
```
*Sets session cookie in response headers*

**Error Responses**:
- 401 Unauthorized: Invalid credentials

---

#### POST /api/v1/auth/logout

End current session.

**Request Body**: None

**Success Response** (200 OK):
```json
{
  "message": "Logged out successfully"
}
```
*Clears session cookie*

---

#### GET /api/v1/auth/me

Get current authenticated user.

**Success Response** (200 OK):
```json
{
  "id": 1,
  "name": "John Doe",
  "email": "john@example.com",
  "role": "student"
}
```

**Error Responses**:
- 401 Unauthorized: Not authenticated

---

## Users

### Endpoints

#### GET /api/v1/users

List all users. **Requires: admin role**

**Query Parameters**:
- `role` (optional): Filter by role (admin, training_manager, student)
- `page` (optional, default: 1): Page number
- `limit` (optional, default: 20, max: 100): Items per page

**Success Response** (200 OK):
```json
{
  "items": [
    {
      "id": 1,
      "name": "John Doe",
      "email": "john@example.com",
      "role": "student",
      "created_at": "2026-03-04T10:30:00Z"
    }
  ],
  "total": 50,
  "page": 1,
  "limit": 20,
  "pages": 3
}
```

**Error Responses**:
- 401 Unauthorized: Not authenticated
- 403 Forbidden: Insufficient permissions (not admin)

---

#### GET /api/v1/users/{id}

Get user by ID. **Requires: admin role OR own user ID**

**Success Response** (200 OK):
```json
{
  "id": 1,
  "name": "John Doe",
  "email": "john@example.com",
  "role": "student",
  "created_at": "2026-03-04T10:30:00Z",
  "updated_at": "2026-03-04T10:30:00Z"
}
```

**Error Responses**:
- 401 Unauthorized: Not authenticated
- 403 Forbidden: Insufficient permissions
- 404 Not Found: User not found

---

#### PATCH /api/v1/users/{id}/role

Change user role. **Requires: admin role**

**Request Body**:
```json
{
  "role": "training_manager"  // "student" or "training_manager" only
}
```

**Success Response** (200 OK):
```json
{
  "id": 1,
  "name": "John Doe",
  "email": "john@example.com",
  "role": "training_manager",
  "updated_at": "2026-03-04T11:00:00Z"
}
```

**Error Responses**:
- 400 Bad Request: Invalid role value (cannot set to admin)
- 401 Unauthorized: Not authenticated
- 403 Forbidden: Insufficient permissions (not admin)
- 404 Not Found: User not found

---

## Courses

### Endpoints

#### GET /api/v1/courses (Public when authenticated)

List all courses.

**Query Parameters**:
- `search` (optional): Search in name and description
- `page` (optional, default: 1): Page number
- `limit` (optional, default: 20, max: 100): Items per page

**Success Response** (200 OK):
```json
{
  "items": [
    {
      "id": 1,
      "name": "Python Fundamentals",
      "description": "Learn Python basics",
      "created_at": "2026-03-04T10:00:00Z",
      "class_count": 3
    }
  ],
  "total": 10,
  "page": 1,
  "limit": 20,
  "pages": 1
}
```

---

#### GET /api/v1/courses/{id}

Get course details with its classes.

**Success Response** (200 OK):
```json
{
  "id": 1,
  "name": "Python Fundamentals",
  "description": "Learn Python basics",
  "created_at": "2026-03-04T10:00:00Z",
  "updated_at": "2026-03-04T10:00:00Z",
  "classes": [
    {
      "id": 1,
      "scheduled_at": "2026-03-15T09:00:00Z",
      "max_capacity": 20,
      "current_enrollment_count": 15,
      "available_spots": 5,
      "is_full": false
    }
  ]
}
```

**Error Responses**:
- 404 Not Found: Course not found

---

#### POST /api/v1/courses

Create a new course. **Requires: training_manager or admin role**

**Request Body**:
```json
{
  "name": "string (required, max 200 chars)",
  "description": "string (optional)"
}
```

**Success Response** (201 Created):
```json
{
  "id": 1,
  "name": "Python Fundamentals",
  "description": "Learn Python basics",
  "created_at": "2026-03-04T10:00:00Z"
}
```

**Error Responses**:
- 400 Bad Request: Validation errors
- 401 Unauthorized: Not authenticated
- 403 Forbidden: Insufficient permissions

---

#### PUT /api/v1/courses/{id}

Update a course. **Requires: training_manager or admin role**

**Request Body**:
```json
{
  "name": "string (required, max 200 chars)",
  "description": "string (optional)"
}
```

**Success Response** (200 OK):
```json
{
  "id": 1,
  "name": "Python Fundamentals Updated",
  "description": "Updated description",
  "updated_at": "2026-03-04T11:00:00Z"
}
```

**Error Responses**:
- 400 Bad Request: Validation errors
- 401 Unauthorized: Not authenticated
- 403 Forbidden: Insufficient permissions
- 404 Not Found: Course not found

---

#### DELETE /api/v1/courses/{id}

Delete a course. **Requires: training_manager or admin role**

**Success Response** (204 No Content)

**Error Responses**:
- 401 Unauthorized: Not authenticated
- 403 Forbidden: Insufficient permissions
- 404 Not Found: Course not found
- 409 Conflict: Course has active enrollments

---

## Classes

### Endpoints

#### GET /api/v1/classes

List all classes with optional filters.

**Query Parameters**:
- `course_id` (optional): Filter by course
- `from_date` (optional): Filter classes scheduled after this date
- `to_date` (optional): Filter classes scheduled before this date
- `available_only` (optional, boolean): Only show classes with available spots
- `page` (optional, default: 1): Page number
- `limit` (optional, default: 20, max: 100): Items per page

**Success Response** (200 OK):
```json
{
  "items": [
    {
      "id": 1,
      "course": {
        "id": 1,
        "name": "Python Fundamentals"
      },
      "scheduled_at": "2026-03-15T09:00:00Z",
      "max_capacity": 20,
      "current_enrollment_count": 15,
      "available_spots": 5,
      "is_full": false
    }
  ],
  "total": 25,
  "page": 1,
  "limit": 20,
  "pages": 2
}
```

---

#### GET /api/v1/classes/{id}

Get class details including enrollment list (for managers).

**Success Response** (200 OK):
```json
{
  "id": 1,
  "course": {
    "id": 1,
    "name": "Python Fundamentals",
    "description": "Learn Python basics"
  },
  "scheduled_at": "2026-03-15T09:00:00Z",
  "max_capacity": 20,
  "current_enrollment_count": 15,
  "available_spots": 5,
  "is_full": false,
  "created_at": "2026-03-04T10:00:00Z",
  "enrollments": [  // Only included for training_manager/admin roles
    {
      "id": 1,
      "student": {
        "id": 2,
        "name": "Jane Student",
        "email": "jane@example.com"
      },
      "enrolled_at": "2026-03-05T14:00:00Z",
      "status": "active"
    }
  ]
}
```

**Error Responses**:
- 404 Not Found: Class not found

---

#### POST /api/v1/classes

Create a new class. **Requires: training_manager or admin role**

**Request Body**:
```json
{
  "course_id": 1,
  "scheduled_at": "2026-03-15T09:00:00Z",
  "max_capacity": 20
}
```

**Success Response** (201 Created):
```json
{
  "id": 1,
  "course_id": 1,
  "scheduled_at": "2026-03-15T09:00:00Z",
  "max_capacity": 20,
  "current_enrollment_count": 0,
  "created_at": "2026-03-04T10:00:00Z"
}
```

**Error Responses**:
- 400 Bad Request: Validation errors (invalid course_id, past date, capacity < 1)
- 401 Unauthorized: Not authenticated
- 403 Forbidden: Insufficient permissions
- 404 Not Found: Course not found

---

#### PUT /api/v1/classes/{id}

Update a class. **Requires: training_manager or admin role**

**Request Body**:
```json
{
  "scheduled_at": "2026-03-16T09:00:00Z",
  "max_capacity": 25
}
```

**Success Response** (200 OK):
```json
{
  "id": 1,
  "course_id": 1,
  "scheduled_at": "2026-03-16T09:00:00Z",
  "max_capacity": 25,
  "updated_at": "2026-03-04T11:00:00Z"
}
```

**Error Responses**:
- 400 Bad Request: Validation errors (capacity less than current enrollment)
- 401 Unauthorized: Not authenticated
- 403 Forbidden: Insufficient permissions
- 404 Not Found: Class not found

---

#### DELETE /api/v1/classes/{id}

Delete a class. **Requires: training_manager or admin role**

**Success Response** (204 No Content)

**Error Responses**:
- 401 Unauthorized: Not authenticated
- 403 Forbidden: Insufficient permissions
- 404 Not Found: Class not found
- 409 Conflict: Class has active enrollments

---

## Enrollments

### Endpoints

#### GET /api/v1/enrollments

List enrollments. Students see their own; managers/admin see all.

**Query Parameters**:
- `class_id` (optional): Filter by class
- `student_id` (optional, admin only): Filter by student
- `status` (optional): Filter by status (active, cancelled)
- `page` (optional, default: 1): Page number
- `limit` (optional, default: 20, max: 100): Items per page

**Success Response** (200 OK):
```json
{
  "items": [
    {
      "id": 1,
      "class": {
        "id": 1,
        "course": {
          "id": 1,
          "name": "Python Fundamentals"
        },
        "scheduled_at": "2026-03-15T09:00:00Z"
      },
      "student": {
        "id": 2,
        "name": "Jane Student"
      },
      "status": "active",
      "enrolled_at": "2026-03-05T14:00:00Z"
    }
  ],
  "total": 5,
  "page": 1,
  "limit": 20,
  "pages": 1
}
```

---

#### POST /api/v1/enrollments

Enroll in a class. **Requires: student role (for self)**

**Request Body**:
```json
{
  "class_id": 1
}
```

**Success Response** (201 Created):
```json
{
  "id": 1,
  "class_id": 1,
  "student_id": 2,
  "status": "active",
  "enrolled_at": "2026-03-05T14:00:00Z"
}
```

**Error Responses**:
- 400 Bad Request: Invalid class_id
- 401 Unauthorized: Not authenticated
- 403 Forbidden: Not a student role
- 404 Not Found: Class not found
- 409 Conflict: Already enrolled in this class
- 422 Unprocessable Entity: Class is full

---

#### DELETE /api/v1/enrollments/{id}

Cancel an enrollment. **Requires: own enrollment OR training_manager/admin role**

**Success Response** (200 OK):
```json
{
  "id": 1,
  "status": "cancelled",
  "updated_at": "2026-03-06T10:00:00Z"
}
```

**Error Responses**:
- 401 Unauthorized: Not authenticated
- 403 Forbidden: Cannot cancel another student's enrollment
- 404 Not Found: Enrollment not found

---

## Health Check

#### GET /api/v1/health (Public)

System health check endpoint.

**Success Response** (200 OK):
```json
{
  "status": "healthy",
  "version": "1.0.0",
  "timestamp": "2026-03-04T12:00:00Z"
}
```

---

## Error Response Format

All error responses follow this structure:

```json
{
  "detail": "Human-readable error message",
  "code": "ERROR_CODE",
  "errors": [  // Optional, for validation errors
    {
      "field": "email",
      "message": "Invalid email format"
    }
  ]
}
```

### Standard Error Codes

| Code | HTTP Status | Description |
|------|-------------|-------------|
| VALIDATION_ERROR | 400 | Request body validation failed |
| UNAUTHORIZED | 401 | Authentication required |
| FORBIDDEN | 403 | Insufficient permissions |
| NOT_FOUND | 404 | Resource not found |
| CONFLICT | 409 | Resource conflict (duplicate, has dependencies) |
| UNPROCESSABLE | 422 | Business rule violation (class full, etc.) |
| INTERNAL_ERROR | 500 | Unexpected server error |

---

## Rate Limiting

No rate limiting in initial version. Consider adding for production:
- 100 requests/minute per authenticated user
- 20 requests/minute for unauthenticated endpoints
