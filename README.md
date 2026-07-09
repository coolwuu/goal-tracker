# Goal Tracker

A cross-team **daily goal tracker** — the demo project for the *Build Your Own AI
Dev Workflow* workshop. Teams have members, members set daily goals, goals move
through a status lifecycle, and progress is logged as check-ins.

It's deliberately small but production-shaped: a real .NET 8 API, a Vue 3 SPA, a
spec-driven workflow you drive from **Spectra** (backed by OpenSpec files), a
`CLAUDE.md` knowledge base, and guardrail hooks — so you can practice the whole
**spec → build → verify** loop on something that behaves like real work.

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

### One-shot toolkit install

New machine? From the workshop folder run `./setup.sh` (macOS / Linux / Git Bash)
or `./setup.ps1` (Windows PowerShell). It clones this repo and installs the whole
toolkit — **OpenSpec**, **Superpowers**, and **Spectra** — for both **Claude Code**
and **Codex CLI**, in one run.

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
openspec/              spec-driven workflow: specs/ · changes/ · changes/archive/
CLAUDE.md              the knowledge base — read it first
docs/                  coding conventions, UX brief, demo-bug patch
```

## The workflow — driven from Spectra

This repo is built to be driven from **Spectra**, a desktop app that gives you a
visual, spec-first flow so you never memorize commands:

1. **discuss** the requirement → 2. **propose** a change → 3. **apply** it in code →
4. **ingest** the results → 5. **archive** the change back into the specs.

Under the hood Spectra writes plain **OpenSpec** files in `openspec/` — `specs/` (current
truth), `changes/` (the in-progress proposal + tasks), `changes/archive/` (shipped history) —
so intent stays agent-readable, but you drive everything from the app.

> Power users can drive the same OpenSpec files from the CLI instead — in Claude Code
> `/opsx:new → /opsx:continue → /opsx:apply → /opsx:verify → /opsx:archive` — but the
> workshop leads with Spectra.

See [`CLAUDE.md`](CLAUDE.md) for architecture, conventions, and the domain glossary,
and [`docs/coding-conventions.md`](docs/coding-conventions.md) for the detailed coding rules.
