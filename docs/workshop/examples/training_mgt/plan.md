# Implementation Plan: Training Management App

**Branch**: `001-training-management-app` | **Date**: March 4, 2026 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `/specs/001-training-management-app/spec.md`

**Note**: This template is filled in by the `/speckit.plan` command. See `.specify/templates/plan-template.md` for the execution workflow.

## Summary

Build a training management application enabling self-service class enrollment for students, course/class management for training managers, and role administration for admins. The system consists of a FastAPI backend with SQLite storage, exposing a REST API consumed by three role-specific web frontends. Deployed as a containerized Azure WebApp.

## Technical Context

**Language/Version**: Python 3.12  
**Primary Dependencies**: FastAPI (API framework), SQLAlchemy (ORM), HTMX + Jinja2 (web UI)  
**Storage**: SQLite (local file-based)  
**Testing**: pytest (unit, integration, API tests)  
**Target Platform**: Azure WebApp (container-based), local development via uv  
**Project Type**: Web application (API + multi-role web frontends)  
**Performance Goals**: 100 concurrent users without degradation (SC-005)  
**Constraints**: <2 second response time for all actions (SC-006)  
**Scale/Scope**: Small-medium organization training management

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

### Pre-Phase 0 Gate (PASSED)

| Principle | Status | Evidence |
|-----------|--------|----------|
| I. Test-First Development | ✅ PASS | pytest specified; tests/ directory in structure |
| II. API-First Architecture | ✅ PASS | FastAPI backend; all frontends consume API; OpenAPI auto-generated |
| III. RBAC | ✅ PASS | 3 roles defined (admin/training manager/student); default student; API auth enforced |
| IV. Azure Cloud Native | ✅ PASS | Container deployment to Azure WebApp; ACR for images; scripts/ for deployment |
| V. Simplicity & Self-Service | ✅ PASS | Name+email signup; self-service enrollment; SQLite storage |

### Post-Design Re-evaluation (PASSED)

| Principle | Status | Evidence from Design Artifacts |
|-----------|--------|--------------------------------|
| I. Test-First Development | ✅ PASS | `quickstart.md` documents pytest commands; `tests/` structure defined with unit/integration separation |
| II. API-First Architecture | ✅ PASS | `contracts/api.md` defines complete REST API; all UI operations go through API endpoints |
| III. RBAC | ✅ PASS | `contracts/api.md` specifies role requirements per endpoint; `data-model.md` defines User.role enum and hierarchy |
| IV. Azure Cloud Native | ✅ PASS | `research.md` documents Docker/uvicorn deployment; `quickstart.md` references deployment scripts |
| V. Simplicity & Self-Service | ✅ PASS | `research.md` chose HTMX+Jinja2 for simplicity; `contracts/api.md` shows minimal registration fields |

**Gate Result**: ✅ ALL PRINCIPLES SATISFIED - Ready for Phase 2 (Task Generation)

## Project Structure

### Documentation (this feature)

```text
specs/001-training-management-app/
├── plan.md              # This file
├── research.md          # Phase 0: Technical decisions and rationale
├── data-model.md        # Phase 1: Entity definitions and relationships
├── quickstart.md        # Phase 1: Developer setup guide
├── contracts/           # Phase 1: API contracts
│   └── api.md           # REST API endpoint specifications
└── tasks.md             # Phase 2: Implementation tasks (created by /speckit.tasks)
```

### Source Code (repository root)

```text
src/
├── __init__.py
├── main.py              # FastAPI application entry point
├── config.py            # Configuration management
├── database.py          # SQLite database setup
├── models/              # SQLAlchemy ORM models
│   ├── __init__.py
│   ├── user.py          # User model (roles: admin, training_manager, student)
│   ├── course.py        # Course model
│   ├── class_.py        # Class model (schedule, capacity)
│   └── enrollment.py    # Enrollment model (student-class relationship)
├── schemas/             # Pydantic schemas for API validation
│   ├── __init__.py
│   ├── user.py
│   ├── course.py
│   ├── class_.py
│   └── enrollment.py
├── api/                 # FastAPI route handlers
│   ├── __init__.py
│   ├── auth.py          # Authentication endpoints (login, register)
│   ├── users.py         # User management endpoints
│   ├── courses.py       # Course CRUD endpoints
│   ├── classes.py       # Class CRUD endpoints
│   └── enrollments.py   # Enrollment endpoints
├── services/            # Business logic layer
│   ├── __init__.py
│   ├── auth.py          # Authentication/authorization logic
│   ├── user.py          # User management logic
│   ├── course.py        # Course management logic
│   ├── class_.py        # Class management logic
│   └── enrollment.py    # Enrollment logic (capacity checks, duplicates)
├── templates/           # Jinja2 HTML templates
│   ├── base.html        # Base template with common layout
│   ├── student/         # Student-facing pages
│   │   ├── catalog.html
│   │   ├── enrollments.html
│   │   └── class_detail.html
│   ├── manager/         # Training manager pages
│   │   ├── dashboard.html
│   │   ├── courses.html
│   │   └── classes.html
│   └── admin/           # Admin pages
│       └── users.html
└── static/              # Static assets (CSS, JS)
    ├── css/
    └── js/

tests/
├── __init__.py
├── conftest.py          # pytest fixtures
├── unit/                # Unit tests for services
│   ├── __init__.py
│   ├── test_auth.py
│   ├── test_enrollment.py
│   └── test_user.py
├── integration/         # API endpoint tests
│   ├── __init__.py
│   ├── test_auth_api.py
│   ├── test_courses_api.py
│   ├── test_classes_api.py
│   └── test_enrollments_api.py
└── fixtures/            # Test data fixtures
    └── __init__.py

scripts/
├── init_db.py           # Database initialization (creates admin)
├── start_dev.ps1        # Local development server
└── deploy_azure.ps1     # Azure deployment script

infra/
├── Dockerfile           # Container definition
└── bicep/               # Azure infrastructure as code
    └── main.bicep
```

**Structure Decision**: Integrated web application with FastAPI backend and Jinja2/HTMX templates for server-rendered UI. This approach follows constitution guidelines (src/models/, src/api/, src/services/) while keeping templates co-located for simplicity. Single src/ directory avoids unnecessary frontend/backend separation since HTMX renders server-side.

## Complexity Tracking

> No constitution violations - table empty

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| *None* | - | - |
