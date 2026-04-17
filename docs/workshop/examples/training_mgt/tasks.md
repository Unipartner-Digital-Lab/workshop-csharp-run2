# Tasks: Training Management App

**Input**: Design documents from `/specs/001-training-management-app/`  
**Prerequisites**: plan.md ✅, spec.md ✅, research.md ✅, data-model.md ✅, contracts/ ✅

**Tests**: Included per Constitution Principle I (Test-First Development - NON-NEGOTIABLE)

**Organization**: Tasks grouped by user story for independent implementation and testing.

## Format: `[ID] [P?] [Story?] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[US#]**: User story label (only in user story phases)
- Include exact file paths in descriptions

---

## Phase 1: Setup (Project Initialization)

**Purpose**: Create project structure and configure dependencies

- [X] T001 Create directory structure per plan.md: src/{models,schemas,api,services,templates,static}, tests/{unit,integration,fixtures}, scripts/, infra/
- [X] T002 Configure pyproject.toml with dependencies: fastapi, uvicorn, sqlalchemy, jinja2, passlib[bcrypt], python-multipart, pytest, pytest-cov, httpx, ruff
- [X] T003 [P] Create src/__init__.py with version info
- [X] T004 [P] Create .env.example with required environment variables (SECRET_KEY, DATABASE_URL, ADMIN_EMAIL, ADMIN_PASSWORD)
- [X] T005 [P] Configure ruff.toml for linting and formatting
- [X] T006 [P] Create .gitignore with Python, SQLite, and environment entries

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core infrastructure that MUST be complete before ANY user story

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

### Database & Configuration

- [X] T007 Implement configuration management in src/config.py (load from environment, defaults for dev)
- [X] T008 Implement database setup in src/database.py (SQLAlchemy engine, session factory, WAL mode)
- [X] T009 Create Base model class with id, created_at, updated_at in src/models/__init__.py

### Enums & Core Types

- [X] T010 [P] Define UserRole enum (admin, training_manager, student) in src/models/enums.py
- [X] T011 [P] Define EnrollmentStatus enum (active, cancelled) in src/models/enums.py

### Authentication Framework

- [X] T012 Implement password hashing utilities (bcrypt) in src/services/auth.py
- [X] T013 Configure SessionMiddleware in src/main.py
- [X] T014 Implement get_current_user dependency in src/api/deps.py (extracts user from session)
- [X] T015 Implement require_role decorator in src/api/deps.py (role hierarchy check)

### Base Templates & Static

- [X] T016 [P] Create base.html template with HTMX, TailwindCSS CDN includes in src/templates/base.html
- [X] T017 [P] Create common CSS styles in src/static/css/styles.css

### Test Infrastructure

- [X] T018 Create pytest fixtures in tests/conftest.py (test client, test database, test users per role)
- [X] T019 [P] Create test data factory helpers in tests/fixtures/__init__.py

### FastAPI Application

- [X] T020 Create FastAPI app instance in src/main.py with session middleware, CORS, static files mount
- [X] T021 Implement health check endpoint GET /api/v1/health in src/api/health.py
- [X] T022 Register all API routers in src/main.py

**Checkpoint**: Foundation ready - user story implementation can begin ✅

---

## Phase 3: User Story 1 - Student Self-Service Sign-Up (Priority: P1) 🎯 MVP

**Goal**: New users can register with name/email/password and log in

**Independent Test**: Visit /register, create account, log in, verify session

### Tests for User Story 1

- [X] T023 [P] [US1] Unit test for password hashing in tests/unit/test_auth.py
- [X] T024 [P] [US1] Unit test for user creation service (default role, email uniqueness) in tests/unit/test_user.py
- [X] T025 [P] [US1] Integration test for POST /api/v1/auth/register in tests/integration/test_auth_api.py
- [X] T026 [P] [US1] Integration test for POST /api/v1/auth/login in tests/integration/test_auth_api.py
- [X] T027 [P] [US1] Integration test for POST /api/v1/auth/logout in tests/integration/test_auth_api.py
- [X] T028 [P] [US1] Integration test for GET /api/v1/auth/me in tests/integration/test_auth_api.py

### Models for User Story 1

- [X] T029 [US1] Create User model in src/models/user.py (id, name, email, password_hash, role, timestamps)
- [X] T030 [US1] Create User Pydantic schemas in src/schemas/user.py (UserCreate, UserResponse, UserLogin)

### Services for User Story 1

- [X] T031 [US1] Implement create_user service in src/services/user.py (hash password, default role, email check)
- [X] T032 [US1] Implement authenticate_user service in src/services/auth.py (verify password, return user)
- [X] T033 [US1] Implement get_user_by_email service in src/services/user.py

### API Endpoints for User Story 1

- [X] T034 [US1] Implement POST /api/v1/auth/register in src/api/auth.py
- [X] T035 [US1] Implement POST /api/v1/auth/login in src/api/auth.py (set session cookie)
- [X] T036 [US1] Implement POST /api/v1/auth/logout in src/api/auth.py (clear session)
- [X] T037 [US1] Implement GET /api/v1/auth/me in src/api/auth.py

### UI for User Story 1

- [X] T038 [P] [US1] Create registration page template in src/templates/auth/register.html
- [X] T039 [P] [US1] Create login page template in src/templates/auth/login.html
- [X] T040 [US1] Implement page routes for /register and /login in src/api/pages.py

**Checkpoint**: Users can register and log in - foundation for all other stories ✅

---

## Phase 4: User Story 2 - Student Course Browsing and Class Enrollment (Priority: P1) 🎯 MVP

**Goal**: Students browse courses, view classes, enroll, manage enrollments

**Independent Test**: Log in as student, browse catalog, enroll in class, view enrollments

### Tests for User Story 2

- [X] T041 [P] [US2] Unit test for enrollment service (capacity check, duplicate prevention) in tests/unit/test_enrollment.py
- [X] T042 [P] [US2] Integration test for GET /api/v1/courses in tests/integration/test_courses_api.py
- [X] T043 [P] [US2] Integration test for GET /api/v1/courses/{id} in tests/integration/test_courses_api.py
- [X] T044 [P] [US2] Integration test for GET /api/v1/classes in tests/integration/test_classes_api.py
- [X] T045 [P] [US2] Integration test for POST /api/v1/enrollments in tests/integration/test_enrollments_api.py
- [X] T046 [P] [US2] Integration test for DELETE /api/v1/enrollments/{id} in tests/integration/test_enrollments_api.py
- [X] T047 [P] [US2] Integration test for GET /api/v1/enrollments (student view) in tests/integration/test_enrollments_api.py

### Models for User Story 2

- [X] T048 [P] [US2] Create Course model in src/models/course.py (id, name, description, timestamps)
- [X] T049 [P] [US2] Create Class model in src/models/class_.py (id, course_id, scheduled_at, max_capacity, timestamps)
- [X] T050 [US2] Create Enrollment model in src/models/enrollment.py (id, student_id, class_id, status, enrolled_at, unique constraint)
- [X] T051 [P] [US2] Create Course Pydantic schemas in src/schemas/course.py (CourseCreate, CourseResponse, CourseWithClasses)
- [X] T052 [P] [US2] Create Class Pydantic schemas in src/schemas/class_.py (ClassCreate, ClassResponse, ClassWithCourse)
- [X] T053 [P] [US2] Create Enrollment Pydantic schemas in src/schemas/enrollment.py (EnrollmentCreate, EnrollmentResponse)

### Services for User Story 2

- [X] T054 [US2] Implement list_courses service in src/services/course.py (with search, pagination)
- [X] T055 [US2] Implement get_course_with_classes service in src/services/course.py
- [X] T056 [US2] Implement list_classes service in src/services/class_.py (with filters)
- [X] T057 [US2] Implement get_class_with_availability service in src/services/class_.py (current_enrollment_count, available_spots)
- [X] T058 [US2] Implement enroll_student service in src/services/enrollment.py (capacity check, duplicate check, transaction)
- [X] T059 [US2] Implement cancel_enrollment service in src/services/enrollment.py (status update)
- [X] T060 [US2] Implement get_student_enrollments service in src/services/enrollment.py

### API Endpoints for User Story 2

- [X] T061 [US2] Implement GET /api/v1/courses in src/api/courses.py
- [X] T062 [US2] Implement GET /api/v1/courses/{id} in src/api/courses.py
- [X] T063 [US2] Implement GET /api/v1/classes in src/api/classes.py
- [X] T064 [US2] Implement GET /api/v1/classes/{id} in src/api/classes.py
- [X] T065 [US2] Implement POST /api/v1/enrollments in src/api/enrollments.py (student only)
- [X] T066 [US2] Implement DELETE /api/v1/enrollments/{id} in src/api/enrollments.py
- [X] T067 [US2] Implement GET /api/v1/enrollments in src/api/enrollments.py

### UI for User Story 2

- [X] T068 [P] [US2] Create course catalog page in src/templates/student/catalog.html
- [X] T069 [P] [US2] Create class detail page in src/templates/student/class_detail.html
- [X] T070 [P] [US2] Create my enrollments page in src/templates/student/enrollments.html
- [X] T071 [US2] Implement student page routes in src/api/pages.py (/, /courses, /courses/{id}, /classes/{id}, /my-enrollments)

**Checkpoint**: Full student self-service flow working - core MVP complete ✅

---

## Phase 5: User Story 3 - Training Manager Course and Class Management (Priority: P2)

**Goal**: Training managers create/edit/delete courses and classes

**Independent Test**: Log in as manager, create course, add class, edit, delete

### Tests for User Story 3

- [X] T072 [P] [US3] Unit test for course CRUD service in tests/unit/test_course.py
- [X] T073 [P] [US3] Unit test for class CRUD service in tests/unit/test_class.py
- [X] T074 [P] [US3] Integration test for POST /api/v1/courses (manager auth) in tests/integration/test_courses_api.py
- [X] T075 [P] [US3] Integration test for PUT /api/v1/courses/{id} in tests/integration/test_courses_api.py
- [X] T076 [P] [US3] Integration test for DELETE /api/v1/courses/{id} in tests/integration/test_courses_api.py
- [X] T077 [P] [US3] Integration test for POST /api/v1/classes in tests/integration/test_classes_api.py
- [X] T078 [P] [US3] Integration test for PUT /api/v1/classes/{id} in tests/integration/test_classes_api.py
- [X] T079 [P] [US3] Integration test for DELETE /api/v1/classes/{id} in tests/integration/test_classes_api.py

### Services for User Story 3

- [X] T080 [US3] Implement create_course service in src/services/course.py
- [X] T081 [US3] Implement update_course service in src/services/course.py
- [X] T082 [US3] Implement delete_course service in src/services/course.py (check for active enrollments)
- [X] T083 [US3] Implement create_class service in src/services/class_.py
- [X] T084 [US3] Implement update_class service in src/services/class_.py (validate capacity >= current enrollment)
- [X] T085 [US3] Implement delete_class service in src/services/class_.py (check for active enrollments)

### API Endpoints for User Story 3

- [X] T086 [US3] Implement POST /api/v1/courses in src/api/courses.py (require training_manager)
- [X] T087 [US3] Implement PUT /api/v1/courses/{id} in src/api/courses.py
- [X] T088 [US3] Implement DELETE /api/v1/courses/{id} in src/api/courses.py
- [X] T089 [US3] Implement POST /api/v1/classes in src/api/classes.py (require training_manager)
- [X] T090 [US3] Implement PUT /api/v1/classes/{id} in src/api/classes.py
- [X] T091 [US3] Implement DELETE /api/v1/classes/{id} in src/api/classes.py

### UI for User Story 3

- [X] T092 [P] [US3] Create manager dashboard page in src/templates/manager/dashboard.html
- [X] T093 [P] [US3] Create course management page in src/templates/manager/courses.html (list, create, edit, delete)
- [X] T094 [P] [US3] Create class management page in src/templates/manager/classes.html (list, create, edit, delete)
- [X] T095 [US3] Implement manager page routes in src/api/pages.py (/manager, /manager/courses, /manager/classes)

**Checkpoint**: Training managers can manage content ✅

---

## Phase 6: User Story 4 - Training Manager Enrollment Oversight (Priority: P2)

**Goal**: Training managers view enrollments per class and manage them

**Independent Test**: Log in as manager, view class, see enrolled students, remove enrollment

### Tests for User Story 4

- [X] T096 [P] [US4] Integration test for GET /api/v1/classes/{id} with enrollments (manager view) in tests/integration/test_classes_api.py
- [X] T097 [P] [US4] Integration test for DELETE /api/v1/enrollments/{id} by manager in tests/integration/test_enrollments_api.py

### Services for User Story 4

- [X] T098 [US4] Implement get_class_enrollments service in src/services/enrollment.py (returns student details)
- [X] T099 [US4] Update get_class_with_availability to include enrollments for managers in src/services/class_.py

### API Endpoints for User Story 4

- [X] T100 [US4] Update GET /api/v1/classes/{id} to include enrollments for training_manager/admin roles in src/api/classes.py

### UI for User Story 4

- [X] T101 [US4] Create class enrollments view in src/templates/manager/class_enrollments.html
- [X] T102 [US4] Add enrollment management (cancel) to manager class view in src/templates/manager/classes.html

**Checkpoint**: Managers have full visibility into enrollments ✅

---

## Phase 7: User Story 5 - Admin User Role Management (Priority: P3)

**Goal**: Admin can view users and change roles between student and training_manager

**Independent Test**: Log in as admin, view users, change role, verify permission change

### Tests for User Story 5

- [X] T103 [P] [US5] Unit test for role change service (hierarchy rules) in tests/unit/test_user.py
- [X] T104 [P] [US5] Integration test for GET /api/v1/users (admin only) in tests/integration/test_users_api.py
- [X] T105 [P] [US5] Integration test for PATCH /api/v1/users/{id}/role in tests/integration/test_users_api.py

### Services for User Story 5

- [X] T106 [US5] Implement list_users service in src/services/user.py (with role filter, pagination)
- [X] T107 [US5] Implement change_user_role service in src/services/user.py (prevent setting admin role)

### API Endpoints for User Story 5

- [X] T108 [US5] Implement GET /api/v1/users in src/api/users.py (require admin)
- [X] T109 [US5] Implement GET /api/v1/users/{id} in src/api/users.py
- [X] T110 [US5] Implement PATCH /api/v1/users/{id}/role in src/api/users.py (require admin)

### UI for User Story 5

- [X] T111 [US5] Create admin users page in src/templates/admin/users.html (list, role change)
- [X] T112 [US5] Implement admin page routes in src/api/pages.py (/admin, /admin/users)

**Checkpoint**: Admin can manage user access ✅

---

## Phase 8: User Story 6 - Initial System Setup (Priority: P3)

**Goal**: Initialization script creates admin account; prevents duplicate runs

**Independent Test**: Run init on fresh DB, verify admin login; run again, verify skip

### Tests for User Story 6

- [X] T113 [P] [US6] Unit test for init script (creates admin, idempotent) in tests/unit/test_init.py

### Implementation for User Story 6

- [X] T114 [US6] Implement init_db.py script in scripts/init_db.py (create tables, check for existing admin, create from env vars)
- [X] T115 [US6] Add init command documentation to quickstart.md

**Checkpoint**: Application can be deployed with initial admin ✅

---

## Phase 9: Deployment & Polish

**Purpose**: Production readiness and cross-cutting concerns

### Deployment

- [X] T116 [P] Create Dockerfile in Dockerfile (multi-stage build, python:3.12-slim, uvicorn)
- [X] T117 [P] Create docker-compose.yml for local dev and production (app, app-dev, init services)
- [X] T118 [P] Create deploy_azure.ps1 script in scripts/deploy_azure.ps1 (ACR push, WebApp deploy)
- [X] T119 [P] Create main.bicep for Azure resources in infra/bicep/main.bicep (WebApp, ACR)

### Documentation

- [X] T120 [P] Update README.md with project overview, setup instructions, and API documentation link
- [X] T121 Validate all steps in quickstart.md work end-to-end

### Security & Polish

- [X] T122 Review and harden CORS settings in src/main.py
- [X] T123 Ensure all passwords meet minimum security requirements
- [X] T124 Add rate limiting consideration comments for production
- [X] T125 Run full test suite and ensure 100% pass rate

**Checkpoint**: Deployment complete ✅

---

## Dependencies & Execution Order

### Phase Dependencies

```
Phase 1 (Setup) ──────► Phase 2 (Foundational) ──────┬──► Phase 3 (US1: Sign-Up) P1
                                                     │
                                                     ├──► Phase 4 (US2: Enrollment) P1
                                                     │
                                                     ├──► Phase 5 (US3: Course Mgmt) P2
                                                     │
                                                     ├──► Phase 6 (US4: Enrollment Oversight) P2
                                                     │
                                                     ├──► Phase 7 (US5: Role Mgmt) P3
                                                     │
                                                     └──► Phase 8 (US6: Init Script) P3
                                                     
All User Stories ──────► Phase 9 (Deployment & Polish)
```

### User Story Dependencies

| Story | Depends On | Can Proceed In Parallel With |
|-------|------------|------------------------------|
| US1 (Sign-Up) | Foundational only | US6 |
| US2 (Enrollment) | Foundational + User model from US1 | US3, US5 after US1 models exist |
| US3 (Course Mgmt) | Foundational + Course/Class models | US2 after models exist |
| US4 (Enrollment Oversight) | US2, US3 | - |
| US5 (Role Mgmt) | US1 | US2, US3, US6 |
| US6 (Init Script) | Foundational + User model | US1, US5 |

### Recommended MVP Path

1. **Phase 1-2**: Setup + Foundational (required)
2. **Phase 3**: US1 Sign-Up (P1) - enables user access
3. **Phase 8**: US6 Init Script (P3) - deploy admin early
4. **Phase 4**: US2 Enrollment (P1) - core value
5. **Phase 5**: US3 Course Management (P2) - content creation
6. **Phase 6**: US4 Enrollment Oversight (P2) - management visibility
7. **Phase 7**: US5 Role Management (P3) - access control
8. **Phase 9**: Deployment & Polish

### Parallel Opportunities per Phase

- **Setup (Phase 1)**: T003, T004, T005, T006 can run in parallel
- **Foundational (Phase 2)**: T010-T011, T016-T017, T018-T019 can run in parallel
- **User Stories**: All test tasks marked [P] within a story can run in parallel
- **US2 Models**: T048, T049, T051, T052, T053 can run in parallel
- **Deployment**: T116-T119, T120 can run in parallel

---

## Summary

| Metric | Count |
|--------|-------|
| Total Tasks | 125 |
| Setup Tasks | 6 |
| Foundational Tasks | 16 |
| US1 (P1) Tasks | 18 |
| US2 (P1) Tasks | 31 |
| US3 (P2) Tasks | 24 |
| US4 (P2) Tasks | 7 |
| US5 (P3) Tasks | 10 |
| US6 (P3) Tasks | 3 |
| Polish Tasks | 10 |
| Parallelizable Tasks | 62 |

**MVP Scope**: Phases 1-4 (US1 + US2) = 71 tasks for core self-service enrollment
