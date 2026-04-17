# Feature Specification: Workshop API Scaffold

**Feature Branch**: `001-workshop-api-scaffold`  
**Created**: 2025-07-20  
**Status**: Draft  
**Input**: User description: "Build workshop API scaffold with courses, classes, users, enrollments, auth, custom agents, and exercise instructions"

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Workshop Participant Builds CRUD Endpoints Using Custom Agent (Priority: P1)

A developer attending the workshop opens the pre-built repository, reads the exercise instructions, and uses the `endpoint-builder` custom agent to generate CRUD and search endpoints for the Courses table. The developer verifies the generated endpoints work by running the API and testing them against the pre-seeded sample data.

**Why this priority**: This is the core value of the entire workshop — participants must be able to use the custom agent to build working endpoints against a functional database. Without this flow, the workshop has no purpose.

**Independent Test**: Can be fully tested by a participant invoking the `endpoint-builder` agent for the Courses table, running the API, and confirming CRUD operations return correct data from the seeded database.

**Acceptance Scenarios**:

1. **Given** the repository is cloned and dependencies are restored, **When** the participant runs the database initialization command, **Then** a SQLite database is created with all tables and populated with sample data.
2. **Given** the database is initialized and the API compiles, **When** the participant uses the `endpoint-builder` agent to generate Courses endpoints, **Then** the agent produces working controller code with CRUD and search operations.
3. **Given** generated endpoints are in place, **When** the participant starts the API and sends requests, **Then** the API responds with correct data from the seeded database.

---

### User Story 2 - Workshop Participant Writes Tests Using Custom Agent (Priority: P1)

A developer uses the `test-architect` custom agent to generate unit tests for the endpoints they built in the previous exercise. The agent produces test classes, configures the test infrastructure, runs the tests, and reports results.

**Why this priority**: Testing is the second pillar of the workshop, teaching developers how to use AI-assisted context engineering to maintain test quality. This is equally critical to the endpoint-building exercise.

**Independent Test**: Can be fully tested by invoking the `test-architect` agent after endpoints exist, running the generated tests, and verifying they pass and cover the expected scenarios.

**Acceptance Scenarios**:

1. **Given** CRUD endpoints exist for a table, **When** the participant uses the `test-architect` agent, **Then** the agent generates test classes with tests covering create, read, update, delete, and search scenarios.
2. **Given** generated tests exist, **When** the participant runs the test suite, **Then** all generated tests pass against the running API with seeded data.
3. **Given** a test fails, **When** the participant reviews the test output, **Then** the failure message clearly indicates what went wrong and which endpoint is involved.

---

### User Story 3 - Administrator Manages Users and Roles (Priority: P2)

An administrator logs in with preconfigured credentials from the configuration file and manages user accounts — viewing all users, changing roles, and deactivating accounts. This scenario is pre-built as part of the scaffold so participants can see a reference implementation.

**Why this priority**: The admin flow provides a reference implementation that workshop participants can study before building their own endpoints. It also ensures the role-based access control system is functional.

**Independent Test**: Can be tested by logging in with the admin credentials from configuration and performing user management operations.

**Acceptance Scenarios**:

1. **Given** the admin credentials are set in the configuration file, **When** the administrator authenticates with those credentials, **Then** the system grants access with administrator privileges.
2. **Given** the administrator is authenticated, **When** they request the list of all users, **Then** the system returns all registered users with their roles.
3. **Given** a user exists, **When** the administrator changes that user's role, **Then** the user's permissions are updated accordingly.

---

### User Story 4 - User Registration and Authentication (Priority: P2)

A new user registers in the system by providing their details and receives credentials to log in. Upon login, they receive a token that identifies their role and determines which API features they can access.

**Why this priority**: Authentication is foundational infrastructure that all role-based features depend on. It must be functional for the manager and student scenarios to work.

**Independent Test**: Can be tested by registering a new user, logging in, and verifying the returned token contains the correct role.

**Acceptance Scenarios**:

1. **Given** no account exists for a user, **When** they register with valid details, **Then** the system creates their account with the default student role.
2. **Given** a registered user, **When** they log in with valid credentials, **Then** the system returns an authentication token with their role information.
3. **Given** a user with an expired or invalid token, **When** they attempt to access a protected endpoint, **Then** the system returns an unauthorized response.

---

### User Story 5 - Manager Manages Courses, Classes, and Teacher Assignments (Priority: P3)

A manager creates and manages courses, sets up classes for those courses, and assigns teachers to classes. **These endpoints are NOT pre-built by the scaffold — they are the Exercise 1 deliverable that workshop participants build using the `endpoint-builder` agent.**

**Why this priority**: This is important business logic but depends on authentication and the basic CRUD infrastructure being in place first.

**Independent Test**: Can be tested by logging in as a manager, creating a course, creating a class under that course, and assigning a teacher to the class.

**Acceptance Scenarios**:

1. **Given** a manager is authenticated, **When** they create a new course with a name and description, **Then** the course is persisted and can be retrieved.
2. **Given** a course exists, **When** the manager creates a class for that course with a schedule and assigns a teacher, **Then** the class is linked to the course and the teacher.
3. **Given** a user without manager role, **When** they attempt to create a course, **Then** the system denies access.

---

### User Story 6 - Student Enrolls in a Class (Priority: P3)

A student browses available classes, views details including the course, schedule, and teacher, and enrolls in a class. The enrollment is recorded and the student can view their enrolled classes. **These endpoints are NOT pre-built by the scaffold — they are the Exercise 2 (advanced) deliverable that participants build using the `endpoint-builder` agent.**

**Why this priority**: Enrollment is the final business feature that ties together all entities. It depends on courses, classes, and user management being functional.

**Independent Test**: Can be tested by logging in as a student, listing available classes, enrolling in one, and verifying the enrollment appears in the student's class list.

**Acceptance Scenarios**:

1. **Given** classes exist with available spots, **When** a student requests the list of available classes, **Then** the system returns classes with course name, schedule, and teacher information.
2. **Given** a student is authenticated, **When** they enroll in an available class, **Then** the enrollment is recorded and the student sees the class in their enrollment list.
3. **Given** a student is already enrolled in a class, **When** they attempt to enroll again, **Then** the system rejects the duplicate enrollment.

---

### User Story 7 - Workshop Instructor Sets Up the Environment (Priority: P1)

The workshop instructor clones the repository, follows the setup guide to restore dependencies and initialize the database, verifies the API starts correctly, and reviews the exercise instructions and custom agent definitions before the session.

**Why this priority**: If the instructor cannot reliably set up and verify the environment, the workshop cannot proceed. This is a gating prerequisite.

**Independent Test**: Can be tested by following the setup guide from a clean clone, running the initialization command, starting the API, and confirming the health endpoint responds.

**Acceptance Scenarios**:

1. **Given** a fresh clone of the repository, **When** the instructor follows the setup guide step by step, **Then** the environment is fully functional within 10 minutes.
2. **Given** the setup is complete, **When** the instructor runs the sample data initialization command, **Then** the database is populated with representative test data across all tables.
3. **Given** the API is running with seeded data, **When** the instructor tests a sample endpoint, **Then** the response contains the expected seeded data.

### Edge Cases

- What happens when a participant tries to enroll a student in a class that has reached its maximum capacity?
- How does the system handle registration with an email address that already exists?
- What happens when a teacher assigned to a class is deactivated by an administrator?
- How does the system respond when the SQLite database file is missing or corrupted on startup?
- What happens when the admin credentials in the configuration file are missing or malformed?
- How does the system handle concurrent enrollment attempts for the last available spot in a class?

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: System MUST provide a SQLite database with tables for courses, classes, users, and enrollments, created via code-first migrations
- **FR-002**: System MUST include a command or script to seed the database with sample data for all tables
- **FR-003**: System MUST support user registration with email, password, and name
- **FR-004**: System MUST authenticate users and return a token containing their role
- **FR-005**: System MUST support four user roles: student, teacher, administrator, and manager
- **FR-006**: System MUST load administrator credentials from `appsettings.json` using pre-filled workshop values (`admin@workshop.local` / `Admin123!`) so participants can run the API with zero configuration after cloning
- **FR-007**: System MUST allow administrators to list, view, update roles, and deactivate user accounts
- **FR-008**: The scaffold MUST include data models, DTOs stubs, and API contracts for Courses so participants can build CRUD and search endpoints using the `endpoint-builder` agent (endpoints are NOT pre-built)
- **FR-009**: The scaffold MUST include data models, DTOs stubs, and API contracts for Classes so participants can build CRUD and search endpoints including teacher assignment (endpoints are NOT pre-built)
- **FR-010**: The scaffold MUST include data models, DTOs stubs, and API contracts for Enrollments so participants can build enrollment endpoints with capacity and duplicate validation (endpoints are NOT pre-built)
- **FR-011**: System MUST prevent duplicate enrollments for the same student and class (enforced in participant-built Enrollments controller)
- **FR-012**: System MUST enforce role-based access control on all management endpoints (pre-built endpoints enforce this; agent instructions specify required roles for generated endpoints)
- **FR-013**: System MUST expose search capabilities on courses, classes, and users (implemented by participants using `endpoint-builder` agent for courses/classes; pre-built for users in admin controller)
- **FR-014**: Repository MUST include an `endpoint-builder` custom agent that produces: DTOs (from scratch), a full controller (CRUD + search), route registration in `Program.cs`, and a companion summary file under `docs/generated/` describing the endpoints added and authorization rules applied
- **FR-015**: Repository MUST include a `test-architect` custom agent with instructions for generating, running, and reporting unit tests for API endpoints
- **FR-016**: Repository MUST include a setup guide with step-by-step instructions for environment configuration
- **FR-017**: Repository MUST include exercise instructions explaining the workshop flow and learning objectives
- **FR-018**: System MUST include a unit test project using MSTest framework
- **FR-019**: Each class MUST have a maximum capacity, and enrollment MUST be rejected when capacity is reached
- **FR-020**: All API error responses MUST use a unified envelope: `{ "error": "message", "errors"?: { "field": ["detail"] } }`. The `errors` field is included only for validation failures. The `endpoint-builder` agent MUST generate this shape for every error case.

### Key Entities

- **User**: Represents any person in the system. Has a name, email, password, and role (student, teacher, administrator, or manager). A user can have only one role. Teachers can be assigned to classes. Students can enroll in classes.
- **Course**: Represents a subject that can be taught. Has a name, description, and duration. A course can have multiple classes.
- **Class**: Represents a specific offering of a course at a given time. Has a schedule, location, maximum capacity, and one assigned teacher. Belongs to exactly one course.
- **Enrollment**: Represents a student's registration in a class. Links one student to one class. A student cannot enroll in the same class more than once.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A workshop participant can go from a fresh clone to a running API with seeded data in under 10 minutes by following the setup guide
- **SC-002**: The `endpoint-builder` agent produces compilable, functional CRUD and search endpoints for any of the four tables when invoked by a participant
- **SC-003**: The `test-architect` agent produces tests that compile, run, and pass for any set of existing endpoints
- **SC-004**: All four database tables are created correctly via migrations and contain representative sample data after running the seed command
- **SC-005**: 90% of workshop participants successfully build at least one complete set of CRUD endpoints within 30 minutes using the custom agent
- **SC-006**: Role-based access control correctly restricts endpoints — unauthorized users receive an appropriate denial response
- **SC-007**: The exercise instructions are clear enough that a participant with no prior Copilot experience can complete the first exercise without additional verbal guidance

## Clarifications

### Session 2025-07-20

- Q: What should the scaffold pre-build beyond auth and admin — Courses, Classes, Enrollments controllers? → A: Auth (`/api/auth`) and Admin (`/api/users`) only. Courses, Classes, and Enrollments controllers are NOT pre-built; they are participant exercises using the `endpoint-builder` agent. The scaffold provides models, DTOs stubs, and API contracts for these entities.
- Q: What should the `endpoint-builder` agent produce when invoked for an entity? → A: Full output — DTOs (created from scratch), controller (all CRUD + search), route registration in `Program.cs`, and a companion `docs/generated/` file summarising what was created, the endpoints added, and the authorization rules applied.
- Q: What is the workshop session format and duration? → A: Primary format is half-day (3–4 hours): 1 instructor-led demo exercise + 2 independent exercises + 1 stretch goal. A secondary self-paced/async format must also be supported — `docs/EXERCISES.md` must serve both by including estimated durations per exercise and clear section markers for structured vs. self-paced readers.
- Q: Should a standard API error response format be enforced across all endpoints? → A: Yes — all errors use a single unified envelope: `{ "error": "Human-readable message", "errors"?: { "field": ["detail"] } }`. The `errors` field is omitted for non-validation errors. The `endpoint-builder` agent MUST always generate this shape.
- Q: What admin credentials should be pre-committed in `appsettings.json`? → A: Pre-filled well-known workshop values: email `admin@workshop.local`, password `Admin123!`, name `Workshop Administrator`. Participants clone and run with zero configuration required. Appropriate for a local SQLite workshop with no production exposure.

## Assumptions

- Workshop participants are developers with basic C# and REST API knowledge but may have no prior experience with GitHub Copilot or AI-assisted development
- The workshop runs in an environment with Visual Studio or VS Code and internet access for Copilot
- SQLite is sufficient for all workshop scenarios; no production database engine is needed
- The admin account is pre-seeded on database initialization using pre-filled credentials committed to `appsettings.json` (`admin@workshop.local` / `Admin123!`). No configuration step is required after cloning.
- JWT-based authentication is used as the standard token mechanism for the API
- The primary workshop format is a half-day session (3–4 hours): 1 instructor-led demo + 2 independent exercises + 1 stretch goal. The exercise guide must also function as a self-paced async resource with per-exercise time estimates.
- No frontend or UI is required — all interactions are through API calls (Swagger/OpenAPI, curl, or HTTP client)
- The repository is hosted on Azure DevOps and participants clone it directly
