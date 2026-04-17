# Workshop Exercises

**Goal**: Learn context engineering with GitHub Copilot by specifying, implementing, and testing REST API features using custom agents.

**Workflow**: Every feature follows the same cycle — **Specify → Implement → Test**.

| Agent | What it does | Prompt example |
| ----- | ------------ | -------------- |
| `@specify` | Creates specifications for a new feature | `@specify Specify CRUD endpoints for Course` |
| `@implement` | Implements a specified feature, calls `@test`, commits | `@implement courses-crud` |
| `@test` | Creates and runs integration tests | `@test Create and run tests for CoursesController` |

---

## Session Planner (Half-Day Format — 3.5 hours)

| Time | Activity | Exercise |
| ---- | -------- | -------- |
| 0:00 – 0:20 | Instructor intro: architecture, agents, workflow | — |
| 0:20 – 1:00 | **Demo together**: full specify → implement → test cycle | Exercise 0 |
| 1:00 – 1:55 | **Independent**: specify and implement Classes + inspect the skill | Exercise 1 |
| 1:55 – 2:15 | **Independent**: run test-audit prompt + inspect the prompt file | Exercise 2 |
| 2:15 – 3:10 | **Advanced**: specify and implement Enrollments | Exercise 3 |
| 3:10 – 3:30 | **Stretch**: improve an agent, add a feature, or try multi-agent delegation | Exercise 4 |

> **Self-paced readers**: follow the exercises in order at your own pace.

---

## Before You Start

1. Complete the setup guide: [`docs/SETUP.md`](SETUP.md)
2. Read the architecture reference: [`docs/ARCHITECTURE.md`](ARCHITECTURE.md)
3. Browse the specs folder to understand the structure:
   - `specs/data-model.md` — entity model
   - `specs/contracts/` — API contracts (Implemented and Planned)
4. The API must be running:
   ```pwsh
   dotnet run --project workshop-csharp.csproj
   ```
   > The database is created and seeded automatically on first start.

---

## Exercise 0 — Demo: Courses (instructor-led, ~40 min)

> The instructor demonstrates the full **Specify → Implement → Test** cycle live. Follow along but do not run it yourself — your first independent exercise is Exercise 1.

### Part A — Specify

**Prompt**:
```
/specify Specify CRUD and search endpoints for Course management. Managers and
Administrators can create, update, and delete courses. All authenticated users
can read courses. Course names must be unique.
```

**What happens**:
1. The agent reads `specs/data-model.md` and `specs/contracts/courses.md` (Planned)
2. Creates `specs/courses-crud/` with `research.md`, `spec.md`, `plan.md`, `tasks.md`
3. Updates `specs/contracts/courses.md` status to `Specified`

**What to observe** (context engineering):
- How the agent uses existing specs as context
- How it structures decisions in `research.md`
- How the task breakdown in `tasks.md` maps to code changes

### Part B — Implement

**Prompt**:
```
/implement courses-crud
```

**What happens**:
1. Creates branch `feature/courses-crud`
2. Creates `Api/DTOs/Courses/` — CourseResponse, CreateCourseRequest, UpdateCourseRequest
3. Creates `Api/Controllers/CoursesController.cs`
4. Updates `specs/contracts/courses.md` status to `Implemented`
5. Creates `docs/courses-crud/README.md`
6. Calls `@test` to create and run integration tests
7. Commits all changes

**Success criteria**:
- `dotnet build` succeeds
- `GET http://localhost:5002/api/courses` returns 401 without a token
- `GET http://localhost:5002/api/courses` returns 200 with 3 seeded courses when authenticated
- All generated tests pass

---

## Exercise 1 — Classes (independent, ~50 min)

**Objective**: Use the full **Specify → Implement → Test** cycle to build the Classes feature.

### Context to read first

- `specs/data-model.md` — focus on Class entity, relationships, FK constraints
- `specs/contracts/classes.md` — the planned contract for Classes
- `docs/ARCHITECTURE.md` — RBAC matrix, controller pattern, FK validation rules

### Step 1 — Specify

```
/specify Specify CRUD and search endpoints for Class management. Classes belong
to a Course and are taught by a Teacher. Managers and Administrators can manage
classes. All authenticated users can read. The TeacherId must reference a user
with the Teacher role. Search should work across class name, course name, and
teacher name. Include enrolledCount in responses.
```

Review the generated specs in `specs/classes-crud/`. Check:
- Does `spec.md` capture the FK validation rules?
- Does `tasks.md` include the join query for enrolledCount?
- Are edge cases covered (invalid TeacherId, delete with active enrollments)?

**Tip**: If something is missing, tell the agent: _"Update the spec to also include..."_

### Step 2 — Implement

```
/implement classes-crud
```

### Step 3 — Verify

```pwsh
# Login as manager
$login = '{"email":"maria@workshop.local","password":"Manager123!"}'
$result = Invoke-RestMethod -Method Post -Uri http://localhost:5002/api/auth/login -ContentType "application/json" -Body $login
$token = $result.token

# List classes
Invoke-RestMethod -Uri http://localhost:5002/api/classes -Headers @{ Authorization = "Bearer $token" }
```

**Success criteria**:
- `dotnet build` → 0 errors
- `dotnet test` → all tests pass
- GET `/api/classes` returns 5 seeded classes with `courseName` and `teacherName`
- POST `/api/classes` with a Student token → 403
- POST `/api/classes` with `teacherId` pointing to a non-Teacher user → 400
- Changes are committed on a `feature/classes-crud` branch

**Hints**:
- `ClassResponse` should include `courseName`, `teacherName`, `enrolledCount` (not just IDs)
- Check how `UsersController.cs` handles search and pagination
- The `delete with active enrollments → 409` rule is in the planned contract

---

### 🔍 Inspect the Skill (5 min)

The `specify` agent used a **skill** to validate the API contract it generated
for Classes. Open the skill file and read through it:

```
.github/skills/contract-validator.skill.md
```

**Observe**:
- The skill is a standalone markdown file — just a structured checklist
- The agent was instructed to apply every check and run the self-review before finishing
- Skills are reusable: the same file could be referenced by other agents (e.g., `implement` to double-check before coding)
- Notice how the skill separates **what to check** (the checklist categories) from **how to structure the output** (the contract format section)

> **Context engineering insight**: Skills let you extract repeatable quality gates
> out of the agent instructions, keeping agents lean while making standards explicit
> and easy to update in one place.

---

## Exercise 2 — Test Audit (independent, ~20 min)

**Objective**: Run the full test suite, generate a bug-fix specification for any
failures, and produce a structured test report — all from a single prompt.

### Run the test-audit prompt

```
/test-audit
```

**What happens**:
1. The `test` agent runs `dotnet test` and collects all results
2. If any tests fail, it creates `specs/bug-fix-<date>/` with a full spec ready for `@implement`
3. It writes `docs/test-report.md` with a summary table, per-controller breakdown, and failure details

**What to observe**:
- The agent executes a multi-step workflow from a single prompt invocation
- Each phase has clear inputs (test output) and outputs (spec files, report)
- The bug-fix spec follows the same structure as a feature spec — `implement` can consume it directly

**After it runs**, check:
- `docs/test-report.md` — review the summary and per-controller table
- `specs/bug-fix-<date>/` — if created, open `spec.md` and `tasks.md`

---

### 🔍 Inspect the Prompt (5 min)

Open the prompt file that powered this exercise:

```
.github/prompts/test-audit.prompt.md
```

**Observe**:
- The prompt is structured in **three numbered phases** — each with a clear goal, inputs, and expected output format
- The output format for `docs/test-report.md` is specified inline with a markdown template — the agent fills it in
- The prompt instructs the agent to continue even if tests fail (don't stop, capture all results)
- Conditional logic is expressed in plain English: _"If no tests failed, skip Phase 2"_

> **Context engineering insight**: A well-structured prompt is essentially a
> mini-program: phases = functions, templates = return types, conditions =
> branching logic. The more precise your output format, the more predictable
> and composable the agent's behaviour becomes.

---

## Exercise 3 — Enrollments (advanced, ~60 min)

**Objective**: Specify and implement Enrollment endpoints with complex business rules.

This feature is more challenging because:
- Different auth rules per endpoint (Students enroll themselves, Managers see all)
- Business rules: capacity check, duplicate prevention, ownership filtering

### Step 1 — Specify

```
/specify Specify enrollment endpoints. Students can enroll themselves in a class
(POST) and view their own enrollments (GET). Managers and Administrators can view
all enrollments and drop any enrollment. Business rules: reject enrollment if the
class is at max capacity, reject duplicate enrollment on the same class, students
can only see their own enrollments. Dropping sets status to Dropped rather than
deleting the record.
```

Review carefully:
- Does the spec capture the ownership filtering (students see only their own)?
- Are the capacity and duplicate checks in the acceptance criteria?
- Does the drop endpoint handle "already dropped" as an error case?

### Step 2 — Implement

```
/implement enrollments
```

### Step 3 — Verify

```pwsh
# Login as student
$login = '{"email":"alice@workshop.local","password":"Student123!"}'
$result = Invoke-RestMethod -Method Post -Uri http://localhost:5002/api/auth/login -ContentType "application/json" -Body $login
$token = $result.token

# Enroll in a class (use one not already enrolled in)
$body = '{"classId":3}'
Invoke-RestMethod -Method Post -Uri http://localhost:5002/api/enrollments -ContentType "application/json" -Headers @{ Authorization = "Bearer $token" } -Body $body

# Try enrolling again — should get 409
Invoke-RestMethod -Method Post -Uri http://localhost:5002/api/enrollments -ContentType "application/json" -Headers @{ Authorization = "Bearer $token" } -Body $body
```

**Edge case to test**:
- Class ID 5 (`Database Design - Single Section`) has `MaxCapacity=3` with 2 active enrollments.
  A third enrollment should succeed; a fourth should return 400.

**Success criteria**:
- Duplicate enrollment → 409
- Full class → 400
- Student viewing another student's enrollments → filtered out
- All generated tests pass
- Changes committed on a feature branch

---

## Exercise 4 — Stretch Goal (open-ended, ~30 min)

Choose **one** of the following challenges:

### Option A — Improve the specify agent

Extend `.github/agents/specify.agent.md` to also:
- Auto-generate a test plan alongside the spec
- Include performance considerations (e.g., N+1 query warnings)
- Add an OpenAPI description in the contract

### Option B — Improve the implement agent

Extend `.github/agents/implement.agent.md` to also:
- Automatically validate the implementation against the contract (run endpoint checks)
- Add XML doc comments on every controller action
- Create a PR description markdown file

### Option C — Specify and implement a new feature

Think of a feature that doesn't exist yet (e.g., attendance tracking, course ratings,
teacher schedule view) and run the full cycle:
1. `@specify` your feature
2. Review and refine the specs
3. `@implement` it

**No fixed success criteria** — the goal is to practice context engineering and
understand how agent instructions shape output quality.

### Option D — Multi-agent bug-fix delegation

> **Advanced** — this exercise touches three files and introduces agent-to-agent orchestration.

Currently the `test-audit` prompt generates the bug-fix spec itself, inside the
`test` agent. A cleaner design delegates that responsibility to the `specify` agent,
which already knows how to produce well-structured specs — and now needs to
distinguish between a **feature request** and a **bug-fix report**.

**Your task**:

1. **Update `.github/prompts/test-audit.prompt.md`** — replace Phase 2's
   inline spec-writing instructions with a delegation step:
   > _"Call the `specify` agent passing the list of failing tests and their
   > error messages. Instruct it to create a bug-fix spec under
   > `specs/bug-fix-<date>/`._"

2. **Update `.github/agents/specify.agent.md`** — add a **Bug-Fix mode**
   section that activates when the input is a list of failing tests rather
   than a feature request. The mode should:
   - Skip the _"Confirm your understanding with the user"_ step (the data is already structured)
   - Map each failing test to a defect entry (`D001`, `D002`, …) in `spec.md`
   - Set the spec status to `Bug Fix` instead of `Draft`
   - Skip updating `specs/contracts/` (no new endpoints are introduced)

3. **Run the full pipeline** to verify:
   ```
   /test-audit
   ```
   Confirm that `specs/bug-fix-<date>/spec.md` was produced by the `specify`
   agent and that its structure matches a normal spec (so `@implement` can
   consume it without changes).

**What you learn**: Agent composition — splitting responsibilities cleanly
across agents so each one stays focused. The `test` agent detects and
describes failures; the `specify` agent formalises them into actionable specs;
the `implement` agent fixes them. Each agent does one thing well.

---

## Key Files Reference

| File | Purpose |
| ---- | ------- |
| `docs/ARCHITECTURE.md` | Conventions, patterns, RBAC — read this first |
| `specs/data-model.md` | Entity model and seed data |
| `specs/contracts/` | API contracts (Implemented and Planned) |
| `Api/Controllers/UsersController.cs` | Full CRUD reference implementation |
| `.github/agents/specify.agent.md` | Specification agent instructions |
| `.github/agents/implement.agent.md` | Implementation agent instructions |
| `.github/agents/test.agent.md` | Test agent instructions |
| `.github/skills/contract-validator.skill.md` | API contract quality checklist (used by `specify`) |
| `.github/prompts/test-audit.prompt.md` | Test audit prompt — run tests, generate bug-fix spec, report |
| `tests/workshop-csharp.Tests/Helpers/TestWebApplicationFactory.cs` | Test infrastructure |
