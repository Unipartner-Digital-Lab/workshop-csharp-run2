# Test Report

**Date**: 2026-04-17 15:31 UTC  
**Total tests**: 23  
**Passed**: 23 ✅  
**Failed**: 0 ❌  
**Skipped**: 0 ⏭️

---

## Summary

The test suite is fully green. All 23 tests across the `SmokeTests` and `CoursesControllerTests` classes passed without failures or skips. The `CoursesController` feature is well-covered with tests for authentication, authorisation, pagination, search, uniqueness enforcement, FK delete guard, and all HTTP status code contracts.

---

## Results by Controller

| Controller | Tests | Passed | Failed | Skipped |
| ---------- | ----- | ------ | ------ | ------- |
| Smoke (app boot) | 1 | 1 | 0 | 0 |
| `CoursesController` | 22 | 22 | 0 | 0 |

### CoursesController breakdown

| Category | Tests |
| -------- | ----- |
| `GET /api/courses` (list + search + pagination) | 4 |
| `GET /api/courses/{id}` | 3 |
| `POST /api/courses` | 6 |
| `PUT /api/courses/{id}` | 5 |
| `DELETE /api/courses/{id}` | 4 |

---

## Failing Tests

> No failures detected — this section is omitted.

---

## Next Steps

- No action required. All tests pass.
- Consider adding tests for untested edge cases, for example:
  - `pageSize` clamping above the maximum (> 100)
  - `description`-only search match (term not in name)
  - Concurrent duplicate-name POST requests
