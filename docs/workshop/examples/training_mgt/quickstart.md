# Quickstart: Training Management App

**Feature**: 001-training-management-app  
**Created**: March 4, 2026

## Prerequisites

- Python 3.12+
- uv package manager ([install guide](https://docs.astral.sh/uv/getting-started/installation/))
- Git

## Local Development Setup

### 1. Clone and Enter Repository

```powershell
cd c:\git-repos\training_management_app
git checkout 001-training-management-app
```

### 2. Create Virtual Environment

```powershell
# Create and activate virtual environment using uv
uv venv .venv
.\.venv\Scripts\Activate.ps1
```

### 3. Install Dependencies

```powershell
# Install all dependencies
uv pip install -e ".[dev]"
```

### 4. Initialize Database

```powershell
# Run database initialization (creates tables and admin account)
python scripts/init_db.py
```

**Default Admin Credentials** (created during init):
- Email: `admin@training.local`
- Password: Set via `ADMIN_PASSWORD` environment variable or prompted during init

### 5. Start Development Server

```powershell
# Option 1: Using script
.\scripts\start_dev.ps1

# Option 2: Direct command
uvicorn src.main:app --reload --host 127.0.0.1 --port 8000
```

### 6. Access Application

- **Student UI**: http://localhost:8000/
- **Manager UI**: http://localhost:8000/manager/
- **Admin UI**: http://localhost:8000/admin/
- **API Docs**: http://localhost:8000/docs (Swagger UI)
- **API ReDoc**: http://localhost:8000/redoc

## Running Tests

```powershell
# Run all tests
pytest

# Run with coverage
pytest --cov=src --cov-report=html

# Run specific test categories
pytest tests/unit/           # Unit tests only
pytest tests/integration/    # API tests only

# Run specific test file
pytest tests/unit/test_enrollment.py -v
```

## Project Structure Overview

```
src/
├── main.py          # Application entry point, route registration
├── config.py        # Environment configuration
├── database.py      # SQLite/SQLAlchemy setup
├── models/          # Database ORM models
├── schemas/         # Pydantic validation schemas
├── api/             # REST API route handlers
├── services/        # Business logic layer
├── templates/       # Jinja2 HTML templates
└── static/          # CSS/JS assets

tests/
├── conftest.py      # Shared pytest fixtures
├── unit/            # Unit tests for services
├── integration/     # API endpoint tests
└── fixtures/        # Test data
```

## Environment Variables

Create a `.env` file in the project root (not committed to git):

```env
# Required
SECRET_KEY=your-secret-key-min-32-chars-random

# Optional (defaults shown)
DATABASE_URL=sqlite:///./training.db
DEBUG=true
LOG_LEVEL=INFO

# For init script
ADMIN_EMAIL=admin@training.local
ADMIN_PASSWORD=<secure-password>
```

## Common Development Tasks

### Create a New Database Migration

Using Alembic (if configured):
```powershell
alembic revision --autogenerate -m "Description of change"
alembic upgrade head
```

### Reset Database

```powershell
# Delete database file and reinitialize
Remove-Item training.db -ErrorAction SilentlyContinue
python scripts/init_db.py
```

### Add a New API Endpoint

1. Define Pydantic schemas in `src/schemas/`
2. Add business logic in `src/services/`
3. Create route handler in `src/api/`
4. Register router in `src/main.py`
5. Write tests in `tests/`

### Add a New Page

1. Create template in `src/templates/`
2. Add route handler returning `TemplateResponse`
3. Use HTMX attributes for dynamic interactions

## Code Style

- Use `ruff` for linting and formatting
- Type hints required for all function signatures
- Docstrings for public functions

```powershell
# Format code
ruff format src/ tests/

# Check linting
ruff check src/ tests/

# Fix auto-fixable issues
ruff check --fix src/ tests/
```

## Troubleshooting

### "Module not found" errors

```powershell
# Ensure you're in the virtual environment
.\.venv\Scripts\Activate.ps1

# Reinstall in editable mode
uv pip install -e ".[dev]"
```

### Database locked errors

SQLite can lock on concurrent writes. Ensure:
- Only one dev server running
- Close any DB browser tools
- Consider WAL mode (enabled by default)

### Session/Cookie issues

- Clear browser cookies for localhost
- Check `SECRET_KEY` is set consistently
- Verify `SameSite` cookie setting for cross-origin requests

## Next Steps

After setup, review:
- [API Contract](contracts/api.md) - REST API specifications
- [Data Model](data-model.md) - Entity definitions
- [Research](research.md) - Technical decisions and rationale
