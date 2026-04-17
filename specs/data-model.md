# Data Model

> **This is a living document.** Update it whenever a new feature adds or modifies entities.

## Entity Relationship Diagram

```text
┌──────────────┐       ┌──────────────┐
│    Course     │       │     User     │
│──────────────│       │──────────────│
│ Id (PK)      │       │ Id (PK)      │
│ Name         │       │ Name         │
│ Description  │       │ Email (UQ)   │
│ DurationHours│       │ PasswordHash │
│ CreatedAt    │       │ Role (enum)  │
│ UpdatedAt    │       │ IsActive     │
└──────┬───────┘       │ CreatedAt    │
       │               │ UpdatedAt    │
       │ 1:N           └──┬───────┬───┘
       │                  │       │
       ▼                  │       │
┌──────────────┐          │       │
│    Class     │          │       │
│──────────────│          │       │
│ Id (PK)      │          │       │
│ CourseId (FK)│──┐       │       │
│ TeacherId(FK)│──┼───────┘       │
│ Name         │  │               │
│ Schedule     │  │               │
│ Location     │  │               │
│ MaxCapacity  │  │               │
│ CreatedAt    │  │               │
│ UpdatedAt    │  │               │
└──────┬───────┘  │               │
       │          │               │
       │ 1:N      │               │
       ▼          │               │
┌──────────────┐  │               │
│  Enrollment  │  │               │
│──────────────│  │               │
│ Id (PK)      │  │               │
│ ClassId (FK) │──┘               │
│ StudentId(FK)│──────────────────┘
│ EnrolledAt   │
│ Status (enum)│
└──────────────┘
```

## Entities

### User

Represents any person in the system. Role determines permissions.

| Field | Type | Constraints | Notes |
| ----- | ---- | ----------- | ----- |
| Id | int | PK, auto-increment | |
| Name | string | Required, max 200 | Display name |
| Email | string | Required, max 256, unique | Login identifier |
| PasswordHash | string | Required | Hashed with PasswordHasher |
| Role | UserRole (enum) | Required | Student, Teacher, Manager, Administrator |
| IsActive | bool | Required, default true | Soft delete; deactivated users cannot log in |
| CreatedAt | DateTime | Required, auto-set | UTC timestamp |
| UpdatedAt | DateTime | Required, auto-set | UTC timestamp, updated on modify |

**Relationships**: One User (Teacher) → Many Classes · One User (Student) → Many Enrollments

### Course

Represents a subject that can be taught across multiple class offerings.

| Field | Type | Constraints | Notes |
| ----- | ---- | ----------- | ----- |
| Id | int | PK, auto-increment | |
| Name | string | Required, max 200, unique | Course title |
| Description | string | Optional, max 2000 | Course overview |
| DurationHours | int | Required, min 1 | Total course hours |
| CreatedAt | DateTime | Required, auto-set | UTC timestamp |
| UpdatedAt | DateTime | Required, auto-set | UTC timestamp |

**Relationships**: One Course → Many Classes

### Class

Represents a specific offering of a course at a given time with a teacher.

| Field | Type | Constraints | Notes |
| ----- | ---- | ----------- | ----- |
| Id | int | PK, auto-increment | |
| CourseId | int | FK → Course.Id, required | |
| TeacherId | int | FK → User.Id, required | Must be a user with Teacher role |
| Name | string | Required, max 200 | Class identifier |
| Schedule | string | Required, max 500 | Human-readable schedule |
| Location | string | Required, max 200 | Room or location |
| MaxCapacity | int | Required, min 1 | Maximum enrollment count |
| CreatedAt | DateTime | Required, auto-set | UTC timestamp |
| UpdatedAt | DateTime | Required, auto-set | UTC timestamp |

**Relationships**: Many Classes → One Course · Many Classes → One Teacher (User) · One Class → Many Enrollments

### Enrollment

Represents a student's registration in a specific class.

| Field | Type | Constraints | Notes |
| ----- | ---- | ----------- | ----- |
| Id | int | PK, auto-increment | |
| ClassId | int | FK → Class.Id, required | |
| StudentId | int | FK → User.Id, required | Must be a user with Student role |
| EnrolledAt | DateTime | Required, auto-set | UTC timestamp |
| Status | EnrollmentStatus (enum) | Required, default Active | Active, Dropped |

**Validation**: Unique constraint on (ClassId, StudentId) · Reject if class at MaxCapacity

## Enumerations

### UserRole
`Student = 0` · `Teacher = 1` · `Manager = 2` · `Administrator = 3`

### EnrollmentStatus
`Active = 0` · `Dropped = 1`

## Indexes

| Table | Index | Columns | Type |
| ----- | ----- | ------- | ---- |
| User | IX_User_Email | Email | Unique |
| Course | IX_Course_Name | Name | Unique |
| Enrollment | IX_Enrollment_ClassId_StudentId | ClassId, StudentId | Unique |
| Class | IX_Class_CourseId | CourseId | Non-unique |
| Class | IX_Class_TeacherId | TeacherId | Non-unique |
| Enrollment | IX_Enrollment_StudentId | StudentId | Non-unique |

## Seed Data

The database is created and seeded automatically on first startup.

| Entity | Count | Notable |
| ------ | ----- | ------- |
| Users | 6 | 1 admin, 1 manager, 2 teachers, 2 students |
| Courses | 3 | Intro to Programming, Web Dev, Database Design |
| Classes | 5 | 2 × Intro, 2 × Web Dev, 1 × DB Design |
| Enrollments | 6 | DB Design class has `MaxCapacity=3` with 2 enrolled (capacity edge case) |

| Role | Email | Password |
| ---- | ----- | -------- |
| Administrator | `admin@workshop.local` | `Admin123!` |
| Manager | `maria@workshop.local` | `Manager123!` |
| Teacher | `smith@workshop.local` | `Teacher123!` |
| Teacher | `johnson@workshop.local` | `Teacher123!` |
| Student | `alice@workshop.local` | `Student123!` |
| Student | `bob@workshop.local` | `Student123!` |
