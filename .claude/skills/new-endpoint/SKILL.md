---
name: new-endpoint
description: Scaffold a new REST endpoint in the Goal Tracker API — request/response DTOs, FluentValidation, a thin controller action, and xUnit tests — following this repo's conventions. Use when adding an API endpoint or a resource action (e.g. "add an endpoint to…", "expose … via the API", "let clients …").
---

# New endpoint scaffold

When asked to add an API endpoint, produce **all** of the following together,
matching CLAUDE.md. Don't stop at the controller.

1. **DTOs** — `src/GoalTracker.Api/Dtos/<Resource>/`:
   - a `record` **request** (only the fields the caller sends),
   - a `record` **response**,
   - an explicit `ToResponse()` mapping extension (no AutoMapper).
   Entities never leave the controller.

2. **Validation** — a `FluentValidation` `AbstractValidator<TRequest>` in
   `src/GoalTracker.Api/Validation/`. It runs automatically via `ValidationFilter`
   and yields `400 application/problem+json`. Don't validate by hand.

3. **Controller action** — in `Controllers/<Resource>Controller.cs`:
   - `async Task<ActionResult<T>>`, a `CancellationToken` argument passed through to the repository,
   - constructor-inject the repository (not a DbContext — there is no EF); it calls the Stored Procedure (step 5),
   - `throw NotFoundException.For<T>(id)` when a parent/entity is missing,
   - `CreatedAtAction(...)` + `201` for creates,
   - keep it thin — put any rule in `Domain/`.

4. **Data access (Stored Procedure + repository)** — no EF, no inline SQL:
   - add the SP to `src/GoalTracker.Api/Data/Sql/002_procs.sql`, named
     `[dbo].[GoalTracker_{Module}_{Function}_{Date}]` (bracket-quoted); reads use `WITH (NOLOCK)`,
     timestamps via `SYSUTCDATETIME()`, values passed as `@Param` (never string-concatenated);
   - register the name in `Data/StoredProcedureNames.cs`;
   - add a method on `Data/Repositories/<Resource>Repository.cs` (Dapper `CommandType.StoredProcedure`,
     enum params via `.ToString()`);
   - if you added/changed a column, edit `Data/Sql/001_schema.sql` (idempotent). No `dotnet ef`.

5. **Tests** — `tests/GoalTracker.Tests/Api/<Resource>ControllerTests.cs`:
   - happy path **and** the error paths (404, validation 400, any 422 rule),
   - use `TestDataFactory` + `CustomWebApplicationFactory` (Testcontainers SQL Server, needs Docker).

**Definition of done:** `dotnet test` is green and coverage stays ≥95%. Show the
output before claiming it's done.
