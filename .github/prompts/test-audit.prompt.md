---
mode: agent
agent: test
description: Run all tests, create a bug-fix spec for failures, and produce a test report
---

## Goal

Perform a **full test audit** of the project by executing the following three
phases in order:

---

## Phase 1 — Run All Tests

1. Run the complete test suite with `dotnet test` from the repository root.
2. Collect every test result: name, outcome (`Passed` / `Failed` / `Skipped`), and failure message if any.
3. Do NOT stop if tests fail — capture all results before proceeding.

---

## Phase 2 — Create a Bug-Fix Spec (if failures exist)

If **one or more tests failed**, create a bug-fix specification so the
`implement` agent can address them later.

### Spec folder

Create `specs/bug-fix-<YYYY-MM-DD>/` (use today's date) with these files:

#### `research.md`

```markdown
# Research: Bug Fix <YYYY-MM-DD>

## Source
Failures detected during automated test audit on <date>.

## Failing Tests

| Test Name | Failure Message | Root Cause Hypothesis |
| --------- | --------------- | --------------------- |
| <test>    | <message>       | <hypothesis>          |
```

For each failing test, analyse the test name, the failure message, and the
relevant controller/service code to form a root-cause hypothesis.

#### `spec.md`

```markdown
# Feature Specification: Bug Fix <YYYY-MM-DD>

**Feature folder**: `specs/bug-fix-<YYYY-MM-DD>`
**Status**: Draft

## Summary
Fix <N> failing tests identified during the test audit of <date>.

## Defects

### D001 — <Test Name>
**Symptom**: <what the test asserts>  
**Root Cause**: <hypothesis from research.md>  
**Fix**: <proposed code change, in prose>

**Acceptance Criteria**:
1. `<TestName>` passes consistently.
2. No previously passing tests regress.
```

#### `tasks.md`

```markdown
# Tasks: Bug Fix <YYYY-MM-DD>

**Input**: [spec.md](spec.md) · [research.md](research.md)

## Phase 1: Fix defects
- [ ] T001 Fix <defect D001> in `<file path>`
- [ ] T002 Fix <defect D002> in `<file path>`

## Phase 2: Verify
- [ ] T003 Run `dotnet test` and confirm all tests pass
```

> If **no tests failed**, skip Phase 2 entirely and write "No failures detected
> — bug-fix spec not required" in the report.

---

## Phase 3 — Produce a Test Report

Write a markdown report to `docs/test-report.md` (create or overwrite):

```markdown
# Test Report

**Date**: <YYYY-MM-DD HH:MM UTC>  
**Total tests**: <N>  
**Passed**: <N> ✅  
**Failed**: <N> ❌  
**Skipped**: <N> ⏭️

---

## Summary

<One paragraph describing the overall health of the test suite.>

---

## Results by Controller

| Controller | Tests | Passed | Failed | Skipped |
| ---------- | ----- | ------ | ------ | ------- |
| AuthController | N | N | N | N |
| UsersController | N | N | N | N |
| CoursesController | N | N | N | N |
| ... | | | | |

---

## Failing Tests

| # | Test Name | Controller | Failure Message |
| - | --------- | ---------- | --------------- |
| 1 | <name> | <controller> | <message> |

> _Omit this section if no tests failed._

---

## Next Steps

- <If failures exist>: Run `@implement bug-fix-<YYYY-MM-DD>` to fix the identified defects.
- <If all pass>: No action required. Consider adding tests for untested edge cases.
```

---

## Completion

After all three phases, reply with:
- A brief summary of what was found
- The path to `docs/test-report.md`
- The path to `specs/bug-fix-<date>/` (or confirmation that no spec was needed)
- The suggested next command, e.g. `@implement bug-fix-<date>`
