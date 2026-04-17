# Skill: API Contract Validator

## Purpose

This skill guides the `specify` agent to produce **complete, consistent, and
production-ready API contracts** for every new feature. Apply it during
**Step 3 — Write the spec** (in `specs/<feature-name>/spec.md`) and when
creating or updating files under `specs/contracts/`.

---

## When to Apply

Invoke this skill whenever you are about to:

- Create a new `specs/contracts/<entity>.md` file
- Add new endpoints to an existing contract
- Review a draft contract for correctness

---

## Contract Completeness Checklist

Run every item below against each endpoint in the contract before finalising.

### 1 — HTTP Methods & Routes

| Check | Requirement |
| ----- | ----------- |
| ✅ Standard CRUD coverage | GET (list), GET (by id), POST, PUT, DELETE are all present unless explicitly excluded |
| ✅ Route naming | Plural noun, kebab-case, matches `[Route("api/[controller]")]` convention |
| ✅ Path parameters | `{id}` is `int` unless the data model uses a different key type |
| ✅ No verb leakage | Routes must NOT contain verbs (e.g. `/api/courses/create` is wrong) |

### 2 — Authorization

Cross-check every endpoint against the RBAC matrix in `docs/ARCHITECTURE.md`.

| Check | Requirement |
| ----- | ----------- |
| ✅ Role specified | Every endpoint states which role(s) can call it |
| ✅ 401 documented | Every protected endpoint lists `401 Unauthorized` for missing token |
| ✅ 403 documented | Every role-restricted endpoint lists `403 Forbidden` for wrong role |
| ✅ No over-privilege | Read endpoints should not require `Administrator` if `Instructor`/`Student` suffices |

### 3 — Request Bodies (POST / PUT)

| Check | Requirement |
| ----- | ----------- |
| ✅ Required vs optional fields | Clearly mark which fields are required |
| ✅ Validation rules stated | Min/max length, range, regex, email format — list them as prose or a table |
| ✅ 400 Bad Request documented | States which validations trigger it |
| ✅ No extra fields | Request body must not include server-managed fields (`id`, `createdAt`) |

### 4 — Response Shapes

| Check | Requirement |
| ----- | ----------- |
| ✅ JSON example provided | Every endpoint has a concrete JSON example |
| ✅ List endpoints paginated | Use `{ "items": [...], "totalCount": N, "page": P, "pageSize": S }` envelope |
| ✅ Optional search param | List endpoints expose `?search=` when the entity has a name/title field |
| ✅ Dates as ISO 8601 | All `DateTime` fields use `"2025-07-20T10:00:00Z"` format in examples |
| ✅ Foreign-key fields included | Related entity ids (e.g. `courseId`) are present in the response shape |

### 5 — Status Code Coverage

For each endpoint, confirm **all** of the following codes are documented where applicable:

| Code | When required |
| ---- | ------------- |
| 200 OK | Successful GET / PUT |
| 201 Created | Successful POST — include `Location` header note |
| 204 No Content | Successful DELETE |
| 400 Bad Request | Validation failure on POST / PUT |
| 401 Unauthorized | Token missing |
| 403 Forbidden | Token valid but wrong role |
| 404 Not Found | Resource with given `{id}` does not exist |
| 409 Conflict | Duplicate unique value (e.g. duplicate enrollment) |

### 6 — Consistency with the Data Model

Before publishing the contract, re-read `specs/data-model.md` and verify:

| Check | Requirement |
| ----- | ----------- |
| ✅ Field names match entity | Contract field names align with EF Core entity property names (camelCase in JSON) |
| ✅ Nullable fields respected | Nullable entity properties (`string?`, `int?`) are marked optional in the contract |
| ✅ Enum values listed | If an entity field is an enum, list all valid string values in the contract |
| ✅ Navigation properties resolved | Related entities are referenced by id in requests and optionally expanded in responses |

### 7 — Edge Cases & Business Rules

Document at least one edge-case scenario per endpoint:

| Scenario type | Example |
| ------------- | ------- |
| Not found | `GET /api/courses/9999` → 404 |
| Conflict | `POST /api/enrollments` for an already-enrolled student → 409 |
| Boundary pagination | `?page=0` or `?pageSize=200` → 400 or clamped |
| Empty result | `GET /api/courses?search=xyzzy` → 200 with `items: []` |
| Partial update ignored | PUT must replace the full resource (no PATCH) |

---

## Output Format

When writing a contract file, use this exact structure:

```markdown
# API Contract: <Entity>

**Base path**: `/api/<entities>`  
**Status**: Planned — not yet implemented  
**Authorization**: Varies by operation (see below)

## GET /api/<entities>
...

## GET /api/<entities>/{id}
...

## POST /api/<entities>
...

## PUT /api/<entities>/{id}
...

## DELETE /api/<entities>/{id}
...
```

---

## Self-Review Step

After drafting the contract, answer these questions. If any answer is **No**,
fix the contract before proceeding:

1. Does every endpoint have at least one JSON example?
2. Are all 4xx/5xx codes listed for each endpoint?
3. Is the auth role for every endpoint consistent with `docs/ARCHITECTURE.md`?
4. Are all entity fields from `specs/data-model.md` represented correctly?
5. Have at least 3 edge cases been documented across the contract?
