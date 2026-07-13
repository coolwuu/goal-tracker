<!-- SPECTRA:START v1.0.2 -->

# Spectra Instructions

This project uses Spectra for Spec-Driven Development(SDD). Specs live in `openspec/specs/`, change proposals in `openspec/changes/`.

## Use `/spectra-*` skills when:

- A discussion needs structure before coding → `/spectra-discuss`
- User wants to plan, propose, or design a change → `/spectra-propose`
- Tasks are ready to implement → `/spectra-apply`
- There's an in-progress change to continue → `/spectra-ingest`
- User asks about specs or how something works → `/spectra-ask`
- Implementation is done → `/spectra-archive`
- Commit only files related to a specific change → `/spectra-commit`

## Workflow

discuss? → propose → apply ⇄ ingest → archive

- `discuss` is optional — skip if requirements are clear
- Requirements change mid-work? Plan mode → `ingest` → resume `apply`

## Parked Changes

Changes can be parked — temporarily moved out of `openspec/changes/`. Parked changes won't appear in `spectra list` but can be found with `spectra list --parked`. To restore: `spectra unpark <name>`. The `/spectra-apply` and `/spectra-ingest` skills handle parked changes automatically.

<!-- SPECTRA:END -->

# CLAUDE.md — Goal Tracker

> The knowledge base for this repo. Read it before you write code — it's the
> context that makes an AI (or a new teammate) work *with* this codebase instead
> of against it. **Rule: correct the AI twice on the same thing → write it down here.**

## What this is

**Goal Tracker** — a cross-team daily goal tracker. Teams contain Members; each
Member sets **daily Goals** (one per date) that move through a status lifecycle;
progress is logged as **CheckIns**. It's a teaching demo: small on purpose, but
production-shaped so the conventions are worth copying.

## Run it

```bash
dotnet build                 # build the solution
dotnet test                  # run all tests — needs Docker (Testcontainers spins a real SQL Server)
docker compose up            # SQL Server 2022 + API [+ web]; API creates DB, runs SQL scripts & seeds in Development
# API:      http://localhost:8080         (Swagger UI at / in Development)
# Frontend: http://localhost:5173 (dev)   — see web/README.md
```

Coverage (the project's quality bar — see "Close criteria"):

```bash
dotnet test --collect:"XPlat Code Coverage" --settings tests/GoalTracker.Tests/coverlet.runsettings
```

## Architecture

Single API project, organized by responsibility. Requests flow top-to-bottom:

```
Controllers/   thin HTTP endpoints, one per resource — no business logic
   │           validate (ValidationFilter) → orchestrate (repository) → map to DTO
Dtos/          request/response records + explicit ToResponse() mapping
Validation/    one FluentValidation validator per request
Domain/        Entities/, Enums/, and the status-lifecycle rule (GoalStatusTransitions)
Data/          IDbConnectionFactory + SqlConnectionFactory, Repositories/ (Dapper → SPs),
   │           Sql/ (001_schema, 002_procs, 003_seed), StoredProcedureNames, DbInitializer
Common/        GlobalExceptionHandler, ValidationFilter, typed exceptions
```

- **Data access is Dapper calling Stored Procedures only** — no EF, no inline SQL. See `docs/coding-conventions.md` §6.
- **web/** — Vue 3 + Vite + TypeScript SPA. Calls the API via relative `/api/...`. The **home page (`/`) is the manager overview** — a read-only table of every team → member → today's goals + status, backed by `GET /api/overview?date=`. Team/member/goal detail pages (under `/teams`) are for editing.
- **openspec/** — the spec-driven workflow (see "How we work" below).
- **tests/** — `Unit/` (rules, validators) and `Api/` (integration over WebApplicationFactory against a Testcontainers SQL Server).

## Tech stack

| Layer     | Choice |
|-----------|--------|
| API       | .NET 8, ASP.NET Core controllers |
| Data      | **Dapper 2.1 + `Microsoft.Data.SqlClient` 5.2**, **SQL Server 2022**, all access through **Stored Procedures** (`[dbo].[GoalTracker_{Module}_{Function}_{Date}]`) |
| Validation| FluentValidation 11 (run by a custom `ValidationFilter`, not the deprecated `FluentValidation.AspNetCore`) |
| Errors    | `Microsoft.AspNetCore.Http.ProblemDetails` (RFC 7807) via `IExceptionHandler` |
| Docs      | Swashbuckle (Swagger) — Development only |
| Frontend  | Vue 3, Vite, TypeScript |
| Tests     | xUnit, FluentAssertions, `Microsoft.AspNetCore.Mvc.Testing`, **`Testcontainers.MsSql`** (real SQL Server), coverlet |

Target framework is `net8.0`; `global.json` pins the SDK with `rollForward: latestMajor`.

## Conventions — quick reference

> See [docs/coding-conventions.md](docs/coding-conventions.md) for the detailed rules. **Read that file before implementing.**

| Category | Rule |
|------|------|
| IDs | `Guid` (`UNIQUEIDENTIFIER`), app-generated `= Guid.NewGuid()`, passed into the SP, never DB-generated |
| Timestamps | `CreatedOn`/`ModifiedOn` written **inside the SP** via `SYSUTCDATETIME()`. Never `GETDATE()` / `DateTime.Now` |
| Data access | **Stored Procedures only** via Dapper (`CommandType.StoredProcedure`). No inline SQL, no string-concat params. Reads use `WITH (NOLOCK)`. No FK constraints (integrity via SP exists-checks) |
| SP naming | `[dbo].[GoalTracker_{Module}_{Function}_{Date}]` (date = create date, `YYYY.MM.DD`). Constants in `Data/StoredProcedureNames.cs`, bracket-quoted |
| DTOs | `record` under `Dtos/<Resource>/`. Explicit `ToResponse()`. No AutoMapper. Entities/rows never leave controllers |
| Controllers | One per resource, constructor-inject the repository, `ActionResult<T>`, `CancellationToken` on every action, `201` + `CreatedAtAction` on create. Keep thin |
| Validation | FluentValidation validator per request, runs via `ValidationFilter`, returns `400 problem+json`. No hand-validation in controllers |
| Errors | `NotFoundException.For<T>(id)` → 404, `InvalidStatusTransitionException` → 422. Everything else → 500. All ProblemDetails |
| Dapper | enum params passed as `.ToString()` (DB stores `VARCHAR`); `DateOnly` via `DateOnlyTypeHandler`; entity `private set`s populated by Dapper |
| Async | async/await end-to-end; pass `CancellationToken` to the repository/SP call |
| Nullable | Nullable reference types on. Avoid `!`. |
| Frontend | Relative `/api` paths only. Typed client. Explicit loading/empty/error states |
| Dates | Always `DateOnly` for goal dates (DB `DATE`). No `DateTime` for date filtering |
| Test | Testcontainers SQL Server via `WebApplicationFactory`. Real SPs executed |
| Git | Classic `.sln`. Schema/SPs live in `Data/Sql/*.sql` (no EF, no `dotnet ef`) |

## Do / Don't

**Do**
- Extend the status rule in `GoalStatusTransitions` only; it's the single source of truth. Validate the transition in C# *before* calling the update SP.
- Add a data operation as a **new Stored Procedure** in `Data/Sql/002_procs.sql` (named per convention) + a method on the matching `Data/Repositories/<Entity>Repository.cs`.
- Keep proposals/specs in `openspec/` ahead of code (see below).

**Don't**
- Don't write inline SQL or string-concatenate parameters — go through a Stored Procedure with `@params`.
- Don't reach for `GETDATE()`/`DateTime.Now`, DB-generated IDs, FK constraints, or `FluentValidation.AspNetCore` (deprecated).
- Don't return entities/rows from controllers or hand-roll error JSON — go through the DTO + ProblemDetails paths.
- Don't add speculative layers/abstractions. Rule of three: duplicate twice before extracting.

## Domain glossary

- **Team** — a group of Members. Name is unique.
- **Member** — belongs to one Team. Email is unique.
- **Goal** — one Member's intention for one **GoalDate** (a `DateOnly`, no time). Has a Title, optional Description, and a Status.
- **GoalStatus lifecycle** — `Planned → InProgress → Done`, and `Planned`/`InProgress → Missed`. `Done` and `Missed` are terminal. The allowed set lives **only** in `Domain/GoalStatusTransitions`; an illegal move returns **422**.
- **CheckIn** — an append-only progress note on a Goal (`Note` + `ProgressPercent` 0–100).
- **Cross-team** — reporting that rolls Goals up by Team (e.g. completion rate = Done ÷ total for a date).

Seed data (Development): teams **Engineering** (Alice, Bob) and **Design** (Carol), each with a goal for today, **plus two backdated "stale" goals** (status unchanged for days) so the `GET /api/goals/stale?days=N` exercise has data to find.

## Close criteria (the quality bar)

- **All tests green** before any commit. `dotnet test` is the gate (needs Docker).
- **≥ 95% line coverage** on `GoalTracker.Api` (currently ~96.5%).
- New behavior ships with a test: a unit test for a rule/validator, an integration test for an endpoint (against the Testcontainers SQL Server), or a stated UI behavior for the frontend.

## Gotchas

- **DB bootstrap**: there's no `docker compose` env-var to auto-create the database (unlike Postgres). `DbInitializer` opens a `master`-scoped connection to `CREATE DATABASE GoalTracker` if missing, then runs `Data/Sql/001_schema.sql` → `002_procs.sql` → `003_seed.sql` (split on `GO`). This runs on app startup in Development **and** in the test fixture — all three scripts are idempotent.
- **Tests need Docker**: integration tests spin a real SQL Server 2022 container via `Testcontainers.MsSql` (`platform: linux/amd64` on arm64). One container is shared across the test classes.
- **arm64 + SQL Server**: the `mcr.microsoft.com/mssql/server:2022-latest` image is x64 — `docker-compose.yml` and the test container both pin `platform: linux/amd64` (runs under emulation).
- **SP names embed dots** (`..._2026.07.09`) → always bracket-quote when calling from C# (`[dbo].[...]`), else `SqlCommand` parses the dots as identifier separators. Constants live in `Data/StoredProcedureNames.cs`.
- **Enums to SPs**: pass `status.ToString()` — Dapper's default binds an enum to its underlying int, but the column is `VARCHAR(20)`.
- **`DateOnly`**: handled by `DateOnlyTypeHandler` (registered in `Program.cs` via `SqlMapper.AddTypeHandler`).
- **No FK constraints** (shop convention): referential integrity is enforced by the SPs' exists-checks + the controllers' `NotFoundException` → 404 flow, not the database.

## How we work — spec-driven (OpenSpec)

Intent lives in `openspec/` as plain files the agent reads before coding:

- `openspec/specs/` — current truth: what the system does now.
- `openspec/changes/` — one in-progress proposal + its tasks + acceptance checks.
- `openspec/changes/archive/` — shipped history, folded back into specs.

Drive it with the slash commands (Claude Code: `/opsx:new` → `/opsx:continue` → `/opsx:apply` → `/opsx:verify` → `/opsx:archive`; the Spectra desktop app does the same via GUI). `openspec/config.yaml` carries the project context injected into every artifact.
