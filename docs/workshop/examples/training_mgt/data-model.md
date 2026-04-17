# Data Model: Training Management App

**Feature**: 001-training-management-app  
**Created**: March 4, 2026  
**Source**: [spec.md](spec.md) Key Entities section

## Entity Relationship Diagram

```
┌─────────────────┐       ┌─────────────────┐
│      User       │       │     Course      │
├─────────────────┤       ├─────────────────┤
│ id (PK)         │       │ id (PK)         │
│ name            │       │ name            │
│ email (UNIQUE)  │       │ description     │
│ password_hash   │       │ created_at      │
│ role            │       │ updated_at      │
│ created_at      │       └────────┬────────┘
│ updated_at      │                │
└────────┬────────┘                │ 1
         │                         │
         │                         ▼ *
         │               ┌─────────────────┐
         │               │      Class      │
         │               ├─────────────────┤
         │               │ id (PK)         │
         │               │ course_id (FK)  │──────┘
         │               │ scheduled_at    │
         │               │ max_capacity    │
         │               │ created_at      │
         │               │ updated_at      │
         │               └────────┬────────┘
         │                        │
         │ 1                      │ 1
         │                        │
         ▼ *                      ▼ *
┌─────────────────────────────────────────┐
│              Enrollment                  │
├─────────────────────────────────────────┤
│ id (PK)                                 │
│ student_id (FK) ────────────────────────┼─→ User.id
│ class_id (FK) ──────────────────────────┼─→ Class.id
│ status                                  │
│ enrolled_at                             │
│ UNIQUE(student_id, class_id)            │
└─────────────────────────────────────────┘
```

## Entities

### User

Represents anyone who interacts with the system.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| `id` | Integer | PK, Auto-increment | Unique identifier |
| `name` | String(100) | NOT NULL | User's display name |
| `email` | String(255) | NOT NULL, UNIQUE | Login identifier |
| `password_hash` | String(255) | NOT NULL | Bcrypt hashed password |
| `role` | Enum | NOT NULL, DEFAULT 'student' | One of: admin, training_manager, student |
| `created_at` | DateTime | NOT NULL, DEFAULT NOW | Account creation timestamp |
| `updated_at` | DateTime | NOT NULL, AUTO UPDATE | Last modification timestamp |

**Validation Rules** (from spec):
- FR-001: Name and email required for registration
- FR-002: Role defaults to 'student' on registration
- FR-003: Email must be unique across all users
- FR-004: Role values restricted to enum set
- FR-017: Admin account created during initialization only

**Role Enum Values**:
```
admin           - Full system access, can change user roles
training_manager - Can manage courses, classes, view enrollments
student         - Can browse courses, enroll in classes
```

### Course

Represents a training topic or subject area.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| `id` | Integer | PK, Auto-increment | Unique identifier |
| `name` | String(200) | NOT NULL | Course title |
| `description` | Text | NULL | Detailed course description |
| `created_at` | DateTime | NOT NULL, DEFAULT NOW | Creation timestamp |
| `updated_at` | DateTime | NOT NULL, AUTO UPDATE | Last modification timestamp |

**Validation Rules** (from spec):
- FR-006: Name required when creating course
- FR-009: Course can be edited/deleted by training managers

**Relationships**:
- Has many `Class` records (one-to-many)

### Class

Represents a specific scheduled instance of a course.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| `id` | Integer | PK, Auto-increment | Unique identifier |
| `course_id` | Integer | FK → Course.id, NOT NULL | Parent course |
| `scheduled_at` | DateTime | NOT NULL | Date and time of the class |
| `max_capacity` | Integer | NOT NULL, CHECK > 0 | Maximum students allowed |
| `created_at` | DateTime | NOT NULL, DEFAULT NOW | Creation timestamp |
| `updated_at` | DateTime | NOT NULL, AUTO UPDATE | Last modification timestamp |

**Validation Rules** (from spec):
- FR-007: Must be associated with a course
- FR-008: Must have schedule and max_capacity
- FR-012: Enrollment blocked when current_enrollment_count >= max_capacity

**Relationships**:
- Belongs to one `Course` (many-to-one)
- Has many `Enrollment` records (one-to-many)

**Computed Properties**:
- `current_enrollment_count`: COUNT of active enrollments for this class
- `available_spots`: max_capacity - current_enrollment_count
- `is_full`: current_enrollment_count >= max_capacity

### Enrollment

Represents a student's registration for a class.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| `id` | Integer | PK, Auto-increment | Unique identifier |
| `student_id` | Integer | FK → User.id, NOT NULL | The enrolled student |
| `class_id` | Integer | FK → Class.id, NOT NULL | The target class |
| `status` | Enum | NOT NULL, DEFAULT 'active' | One of: active, cancelled |
| `enrolled_at` | DateTime | NOT NULL, DEFAULT NOW | Enrollment timestamp |

**Constraints**:
- UNIQUE(student_id, class_id) - Prevents duplicate enrollments (FR-013)

**Validation Rules** (from spec):
- FR-011: Only students can enroll (role check)
- FR-012: Cannot enroll if class is at capacity
- FR-013: Cannot enroll in same class twice (unique constraint)
- FR-016: Student can cancel (status → cancelled)

**Status Enum Values**:
```
active    - Currently enrolled
cancelled - Enrollment cancelled by student or manager
```

**Relationships**:
- Belongs to one `User` (the student)
- Belongs to one `Class`

## State Transitions

### Enrollment Status

```
                    ┌─────────────────┐
                    │                 │
     enroll()       │     active      │
    ──────────────► │                 │
                    └────────┬────────┘
                             │
                             │ cancel()
                             │
                             ▼
                    ┌─────────────────┐
                    │                 │
                    │   cancelled     │
                    │                 │
                    └─────────────────┘
```

**Transition Rules**:
- `active → cancelled`: Student cancels or manager removes
- No transition from `cancelled` (student must re-enroll, creating new record)

### User Role

```
                    ┌─────────────────┐
     register()     │                 │
    ──────────────► │    student      │◄────────────────┐
                    │                 │                  │
                    └────────┬────────┘                  │
                             │                           │
                             │ admin.promote()           │ admin.demote()
                             │                           │
                             ▼                           │
                    ┌─────────────────┐                  │
                    │                 │                  │
                    │ training_manager│ ─────────────────┘
                    │                 │
                    └─────────────────┘

    ┌─────────────────┐
    │                 │
    │      admin      │  ← Created only during init process
    │                 │
    └─────────────────┘
```

**Transition Rules**:
- Users always start as `student` (FR-002)
- Only `admin` can change roles (FR-019)
- `admin` role cannot be assigned through role change (only init)

## Indexes

### Performance Indexes

| Table | Index | Columns | Purpose |
|-------|-------|---------|---------|
| User | idx_user_email | email | Login lookup |
| User | idx_user_role | role | Filter by role (admin page) |
| Class | idx_class_course | course_id | List classes for course |
| Class | idx_class_schedule | scheduled_at | Sort by date |
| Enrollment | idx_enrollment_student | student_id | Student's enrollments |
| Enrollment | idx_enrollment_class | class_id | Class roster |
| Enrollment | idx_enrollment_status | status | Filter active enrollments |

### Unique Constraints

| Table | Constraint | Columns | Enforces |
|-------|------------|---------|----------|
| User | uq_user_email | email | FR-003: Unique emails |
| Enrollment | uq_enrollment_student_class | (student_id, class_id) | FR-013: No duplicates |

## SQLAlchemy Model Hints

```python
# Enum definitions
class UserRole(str, Enum):
    ADMIN = "admin"
    TRAINING_MANAGER = "training_manager"
    STUDENT = "student"

class EnrollmentStatus(str, Enum):
    ACTIVE = "active"
    CANCELLED = "cancelled"

# Relationship patterns
class Course(Base):
    classes = relationship("Class", back_populates="course", cascade="all, delete-orphan")

class Class(Base):
    course = relationship("Course", back_populates="classes")
    enrollments = relationship("Enrollment", back_populates="class_")

class Enrollment(Base):
    student = relationship("User", back_populates="enrollments")
    class_ = relationship("Class", back_populates="enrollments")
```
