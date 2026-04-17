# Research: Training Management App

**Feature**: 001-training-management-app  
**Created**: March 4, 2026  
**Purpose**: Document technical decisions and research findings for implementation

## Research Tasks

Based on technical context analysis, the following decisions required research:

1. Web UI Framework selection
2. Authentication and session management
3. SQLite concurrency handling for enrollment
4. Password security implementation
5. FastAPI project structure best practices
6. Container deployment configuration

---

## 1. Web UI Framework Selection

**Decision**: HTMX + Jinja2 (server-rendered templates)

**Rationale**:
- **Simplicity**: Single Python codebase; no separate frontend build toolchain
- **Constitution Alignment**: Principle V mandates simplicity; SPA frameworks add complexity
- **Team Expertise**: Python-centric project; reduces context switching
- **Performance**: Server-rendered HTML with progressive enhancement meets <2s requirement
- **SEO-friendly**: Server-rendered pages work without JavaScript
- **HTMX Benefits**: Modern interactivity (partial updates, transitions) without full SPA complexity

**Alternatives Considered**:

| Alternative | Rejected Because |
|-------------|------------------|
| React/Vue SPA | Requires separate build pipeline, npm ecosystem, API CORS config; violates simplicity principle |
| Streamlit | Not suited for multi-user RBAC web apps; limited customization |
| Flask + Jinja2 | FastAPI mandated by constitution; similar pattern applies |
| Pure Jinja2 | HTMX adds modern UX (no page reloads) with minimal overhead |

**Implementation Notes**:
- Use `jinja2` templates with FastAPI's `Jinja2Templates`
- Include HTMX via CDN (`<script src="https://unpkg.com/htmx.org@1.9.x"></script>`)
- Use `hx-get`, `hx-post`, `hx-swap` for dynamic interactions
- CSS framework: TailwindCSS via CDN for rapid UI development

---

## 2. Authentication and Session Management

**Decision**: Session-based authentication with secure cookies

**Rationale**:
- **Browser Compatibility**: Sessions work natively with server-rendered pages
- **Simplicity**: No client-side token storage management
- **Security**: HttpOnly cookies prevent XSS token theft
- **Constitution Alignment**: Standard web auth pattern; no over-engineering

**Alternatives Considered**:

| Alternative | Rejected Because |
|-------------|------------------|
| JWT (stateless) | Adds complexity for server-rendered app; token refresh logic; overkill for this scale |
| OAuth2/OIDC | External IdP setup overhead; spec says simple email/password |
| API Keys | Not suited for browser-based user sessions |

**Implementation Notes**:
- Use `starlette.middleware.sessions.SessionMiddleware`
- Store session data server-side (in-memory for dev, consider Redis for production scale)
- Session contains: `user_id`, `role`, `login_timestamp`
- Cookie settings: `HttpOnly=True`, `SameSite=Lax`, `Secure=True` (production)
- Session timeout: 24 hours (configurable)

**Password Security**:
- Use `passlib` with `bcrypt` for password hashing
- Minimum 12 rounds for bcrypt
- Never store plaintext passwords
- Use `secrets.compare_digest` for timing-safe comparison

---

## 3. SQLite Concurrency for Enrollment

**Decision**: Database-level constraints + optimistic locking pattern

**Rationale**:
- **Edge Case from Spec**: "What happens when a student tries to enroll in a class that has just filled up (race condition)?"
- **SQLite Limitation**: Single writer at a time; needs careful handling
- **Solution**: Unique constraint + capacity check in transaction

**Alternatives Considered**:

| Alternative | Rejected Because |
|-------------|------------------|
| PostgreSQL | Constitution mandates SQLite; would require infrastructure change |
| Application-level locks | Complex; error-prone; doesn't scale |
| Queue-based enrollment | Over-engineering for 100 concurrent users |

**Implementation Notes**:

```python
# Enrollment transaction pattern
async def enroll_student(db: Session, student_id: int, class_id: int):
    # Check capacity within transaction
    class_ = db.query(Class).filter(Class.id == class_id).with_for_update().first()
    current_count = db.query(Enrollment).filter(
        Enrollment.class_id == class_id,
        Enrollment.status == 'active'
    ).count()
    
    if current_count >= class_.max_capacity:
        raise CapacityExceededError("Class is full")
    
    # Unique constraint prevents duplicate enrollment
    enrollment = Enrollment(student_id=student_id, class_id=class_id)
    db.add(enrollment)
    db.commit()
```

- Add unique constraint: `(student_id, class_id)` on enrollments table
- SQLite WAL mode for better concurrent read performance: `PRAGMA journal_mode=WAL`
- Wrap enrollment in explicit transaction with immediate commit

---

## 4. FastAPI Project Structure

**Decision**: Layered architecture (API → Services → Models)

**Rationale**:
- **Constitution Mandate**: "Models in src/models/, API in src/api/, Business logic in src/services/"
- **Testability**: Services can be unit tested without HTTP overhead
- **Separation of Concerns**: Clean boundaries between layers

**Layer Responsibilities**:

| Layer | Responsibility | Depends On |
|-------|----------------|------------|
| `api/` | HTTP handling, request validation, response formatting | `services/`, `schemas/` |
| `services/` | Business logic, authorization checks, orchestration | `models/` |
| `models/` | Database entities, relationships, ORM mapping | SQLAlchemy |
| `schemas/` | Pydantic models for API validation | None |

**Implementation Notes**:
- Use dependency injection for database sessions
- Services receive `db: Session` as parameter
- API routes never directly query models; always through services
- Use `APIRouter` for modular route organization

---

## 5. Container Deployment Configuration

**Decision**: Multi-stage Docker build with uvicorn

**Rationale**:
- **Constitution**: Azure WebApp container deployment mandated
- **Image Size**: Multi-stage reduces final image size
- **Production Server**: uvicorn with gunicorn for production

**Alternatives Considered**:

| Alternative | Rejected Because |
|-------------|------------------|
| Single-stage build | Larger image with build dependencies |
| Hypercorn | uvicorn more common in FastAPI ecosystem |
| Azure App Service (non-container) | Constitution specifies container deployment |

**Implementation Notes**:

```dockerfile
# Multi-stage build
FROM python:3.12-slim as builder
WORKDIR /app
COPY pyproject.toml .
RUN pip install uv && uv pip install --system -r pyproject.toml

FROM python:3.12-slim
WORKDIR /app
COPY --from=builder /usr/local/lib/python3.12/site-packages /usr/local/lib/python3.12/site-packages
COPY src/ ./src/
COPY scripts/init_db.py ./scripts/

EXPOSE 8000
CMD ["uvicorn", "src.main:app", "--host", "0.0.0.0", "--port", "8000"]
```

- Use `python:3.12-slim` base image
- Non-root user in production
- Health check endpoint: `GET /health`
- Environment variables for configuration (DATABASE_URL, SECRET_KEY)

---

## 6. Role-Based Access Control Implementation

**Decision**: Decorator-based route protection with role hierarchy

**Rationale**:
- **Constitution Principle III**: Strict RBAC enforcement
- **Clarity**: Decorators make authorization requirements visible
- **Hierarchy**: Admin > Training Manager > Student

**Implementation Notes**:

```python
from functools import wraps
from enum import Enum

class Role(str, Enum):
    ADMIN = "admin"
    TRAINING_MANAGER = "training_manager"
    STUDENT = "student"

ROLE_HIERARCHY = {
    Role.ADMIN: 3,
    Role.TRAINING_MANAGER: 2,
    Role.STUDENT: 1
}

def require_role(minimum_role: Role):
    def decorator(func):
        @wraps(func)
        async def wrapper(*args, **kwargs):
            user = get_current_user()  # From session
            if ROLE_HIERARCHY[user.role] < ROLE_HIERARCHY[minimum_role]:
                raise HTTPException(403, "Insufficient permissions")
            return await func(*args, **kwargs)
        return wrapper
    return decorator

# Usage
@router.post("/courses")
@require_role(Role.TRAINING_MANAGER)
async def create_course(course: CourseCreate, db: Session = Depends(get_db)):
    ...
```

---

## Summary of Technical Decisions

| Area | Decision | Key Rationale |
|------|----------|---------------|
| UI Framework | HTMX + Jinja2 | Simplicity; single codebase; constitution alignment |
| Authentication | Session cookies | Browser-native; secure; simple |
| Concurrency | DB constraints + transactions | Handles race conditions; SQLite compatible |
| Architecture | Layered (API/Services/Models) | Constitution mandate; testable |
| Deployment | Multi-stage Docker + uvicorn | Small image; production-ready |
| Authorization | Decorator-based RBAC | Clear; maintainable; enforces hierarchy |

All technical decisions align with constitution principles. No NEEDS CLARIFICATION items remain.
