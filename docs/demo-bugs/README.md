# Demo bug: InProgress → Done blocked

**This is intentional demo scaffolding for the Superpowers `systematic-debugging`
workshop segment — not a real defect.** It ships as a patch, not applied code,
so the repo stays green until the facilitator wants to teach.

## Teaching point

The lesson is "trace the symptom back to its single source of truth."

- **Observed symptom**: `PATCH /api/goals/{id}/status` with `{"status":"Done"}`
  on a goal that's currently `InProgress` returns **422** (`application/problem+json`),
  even though `InProgress → Done` is supposed to be a legal transition.
- **Root cause**: one line in `Domain/GoalStatusTransitions.cs` — the
  `Allowed` dictionary's `InProgress` entry is missing `GoalStatus.Done` from
  its allowed-targets array. Per `CLAUDE.md`, this table is the **only** place
  the lifecycle rule is supposed to live, so the bug is one hop away from the
  symptom: a learner has to resist the urge to patch the controller or the
  exception handler and instead walk back to the domain rule that both the
  controller and the unit tests depend on.

## Apply

```bash
git apply docs/demo-bugs/inprogress-to-done-blocked.patch
```

## See it fail

```bash
dotnet test
```

Observed result: `Failed: 2, Passed: 74, Total: 76`.

Failing tests:

- `GoalTracker.Tests.Api.GoalsControllerTests.PatchStatus_InProgressToDone_MarksGoalDone` —
  the observable symptom: a full `Planned → InProgress → Done` walk through the
  API expects `200 OK` on the final PATCH but gets **422** instead. This is the
  test a facilitator should point a learner at first — it's the API-level
  reproduction of the bug report ("marking an in-progress goal Done fails").
- `GoalTracker.Tests.Unit.GoalStatusTransitionsTests.IsAllowed_ReturnsExpectedResult(from: InProgress, to: Done, expected: True)` —
  the smoking-gun confirmation once the learner traces the symptom back to the
  transitions table.

## Revert

```bash
git apply -R docs/demo-bugs/inprogress-to-done-blocked.patch
```

Confirmed baseline after revert: `Failed: 0, Passed: 76, Total: 76`.
