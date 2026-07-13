# Goal Tracker

A cross-team **daily goal tracker** — the demo project for the *Build Your Own AI
Dev Workflow* workshop. Teams have members, members set daily goals, goals move
through a status lifecycle, and progress is logged as check-ins.

It's deliberately small but production-shaped: a real .NET 8 API and a Vue 3 SPA,
so you can practice a real **spec → build → verify** loop on something that behaves
like real work.

## Quick start

```bash
# 1. Clone
git clone https://github.com/coolwuu/goal-tracker.git goal-tracker
cd goal-tracker

# 2. Build
dotnet build

# 3. Run everything (SQL Server 2022 + API [+ web])
docker compose up
```

- **API** → http://localhost:8080  (Swagger UI at `/` in Development)
- **Frontend** → see [`web/README.md`](web/README.md) (`cd web && npm install && npm run dev` → http://localhost:5173)

On startup in Development the API **creates the database, runs its SQL scripts
(`Data/Sql/001_schema → 002_procs → 003_seed`), and seeds** — so there's data to
see immediately (teams *Engineering* and *Design* with a few goals). No EF, no migrations.

## Test

```bash
dotnet test                 # all tests must pass before committing
dotnet test --collect:"XPlat Code Coverage" --settings tests/GoalTracker.Tests/coverlet.runsettings
```

Quality bar: **≥ 95% line coverage** on the API project.

## Layout

```
src/GoalTracker.Api/   .NET 8 Web API (controllers, Dapper + SQL Server via Stored Procedures, FluentValidation)
web/                   Vue 3 + Vite + TypeScript SPA
tests/                 xUnit unit + integration tests
docs/                  UX brief, demo-bug patch
```
