# Coding Conventions

> This file defines the writing conventions for all code. **If it isn't written down, it relies on memory — and the agent will hit a trap.**
> Rule source: split out from `goal-tracker/CLAUDE.md` + `Program.cs` + actual codebase patterns.
> Stack: .NET 8 API · **Dapper + SQL Server 2022** · **All data access goes through Stored Procedures** · Vue 3 SPA.

---

## 1. Entity Writing Rules

### 1.1 Primary Key

- Always `Guid` (`UNIQUEIDENTIFIER` on the DB side), generated in the **application layer**: `= Guid.NewGuid()`.
- Never use DB-generated values (no `NEWID()` default on the table, no identity). The app generates the Id and passes it into the SP.
- Getter only: `public Guid Id { get; private set; } = Guid.NewGuid();`

### 1.2 Timestamps

| Field | Type | Written by |
|------|------|--------|
| `CreatedOn` | `DateTime` (`DATETIME2(3)`) | **SP via `SYSUTCDATETIME()` on INSERT** |
| `ModifiedOn` | `DateTime?` | **SP via `SYSUTCDATETIME()` on UPDATE**; null until the first edit |

**Timestamps are always written by the SP using `SYSUTCDATETIME()` (UTC). `GETDATE()` (local timezone) is forbidden, and using `DateTime.Now` in C# is forbidden.** UTC is used consistently throughout. (Exception: the seed script explicitly backfills past dates to create "stale" data.)

### 1.3 Entity Properties

- `string` is unconditionally initialized to `= string.Empty`, never null (nullable reference types are enabled).
- `string?` is used only for fields that can genuinely be null (e.g. `Description`).
- `Guid` foreign keys use `Guid` without `?` (required relationship); only optional relationships add `?`.
- Navigation properties use `init`: `public Member? Member { get; init; }` (populated manually by the repository after Dapper reads.)

### 1.4 Collection Initialization

```csharp
public ICollection<CheckIn> CheckIns { get; init; } = new List<CheckIn>();
```

---

## 2. DTO Writing Rules

### 2.1 Always use `record`

```csharp
// Response
public record GoalResponse(
    Guid Id, Guid MemberId, DateOnly GoalDate, string Title,
    string? Description, GoalStatus Status, DateTime CreatedOn, DateTime? ModifiedOn);

// Request
public record CreateGoalRequest(DateOnly GoalDate, string Title, string? Description);
```

### 2.2 Don't use AutoMapper

Mapping uses only explicit `ToResponse()` extension methods (placed in `Dtos/<Resource>/*Mappings.cs`).

### 2.3 Entities never leave the controller

- The controller returns `GoalResponse` (record), never `Goal` (entity).
- **Rows read from the SP via Dapper are also never returned directly** — they're first materialized into an entity/record, then `ToResponse()`.

---

## 3. Controller Writing Rules

### 3.1 Structure

- One controller file per resource.
- Constructor injection of the **repository** (not DbContext — EF is gone):
  ```csharp
  public class GoalsController(GoalRepository goals, MemberRepository members) : ControllerBase { ... }
  ```
- Every action returns `ActionResult<T>`; the last parameter is `CancellationToken cancellationToken`, threaded all the way through to the repository / SP.

### 3.2 HTTP Methods

| Action | Method | Status Code |
|------|------|--------|
| Create | `HttpPost` | `201 Created` + `CreatedAtAction` |
| Read (by ID) | `HttpGet` | `200 OK` |
| Read (list) | `HttpGet` | `200 OK` + `IReadOnlyList<T>` |
| Update | `HttpPut` | `200 OK` |
| Status change | `HttpPatch` | `200 OK` |

### 3.3 Controllers must stay thin

- Only: validate (see §4) → orchestrate (call the repository) → map to DTO (§2.2).
- No business rules here; rules live in `Domain/` (e.g. `GoalStatusTransitions`). Status transitions are checked in C# **before** calling the SP.
- Don't catch exceptions for flow control; throw typed exceptions (§5) and let `GlobalExceptionHandler` handle them.

---

## 4. Validation

### 4.1 One FluentValidation validator per request

```csharp
public sealed class CreateGoalRequestValidator : AbstractValidator<CreateGoalRequest>
{
    public CreateGoalRequestValidator() => RuleFor(x => x.Title).NotEmpty().MaximumLength(300);
}
```

### 4.2 Automatically run by `ValidationFilter` → `400 application/problem+json`

- `ValidationFilter` (registered globally in `Program.cs`) runs the matching validator before the action executes; a failure short-circuits with 400 + field-level errors.
- Registered automatically via `builder.Services.AddValidatorsFromAssemblyContaining<Program>()`.

### 4.3 Hand-written validation in the controller is forbidden

- No `if (x < 1) return BadRequest(...)` inside an action. Validation always goes through the validator + `ValidationFilter`.
- **Forbidden**: `FluentValidation.AspNetCore` (deprecated) — use this project's custom `ValidationFilter`.

---

## 5. Errors

### 5.1 Use typed exceptions, don't hand-roll error JSON

- Not found (including when a parent on the route doesn't exist): `throw NotFoundException.For<T>(id);`
- Illegal status transition: `throw new InvalidStatusTransitionException(from, to);`

### 5.2 Status code mapping (centralized in `GlobalExceptionHandler`)

| Exception | Status Code |
|-----------|--------|
| `NotFoundException` | **404** |
| `InvalidStatusTransitionException` | **422** |
| Everything else unhandled | **500** (logged, no details leaked) |

### 5.3 Everything goes through `ProblemDetails` (RFC 7807)

- `AddProblemDetails()` + `IExceptionHandler`. The controller never assembles error JSON itself and never sets the status code itself.

---

## 6. Data Access — Dapper + Stored Procedures

> **Iron rule: all DB access always goes through a Stored Procedure.** No inline SQL in C#, no string-concatenated SQL.

### 6.1 SP Naming

- Format: **`[dbo].[GoalTracker_{Module}_{Function}_{Date}]`**, Date = the SP's creation date (`YYYY.MM.DD`, using dots), e.g. `[dbo].[GoalTracker_Team_AddMember_2026.01.02]`.
- Module ∈ {Team, Member, Goal, CheckIn, Overview}.
- Constants are centralized on the C# side: `Data/StoredProcedureNames.cs`. Names contain dots, so calls **always bracket-quote** them (`[dbo].[...]`), otherwise `SqlCommand` will parse the dots as multi-part identifier separators.

### 6.2 SP Writing Conventions

```sql
CREATE OR ALTER PROCEDURE [dbo].[GoalTracker_Team_Create_2026.07.09]
    @Id UNIQUEIDENTIFIER,
    @Name NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Teams (Id, Name, CreatedOn, ModifiedOn)
    VALUES (@Id, @Name, SYSUTCDATETIME(), NULL);   -- Timestamp written by the SP, not passed by the app

    SELECT Id, Name, CreatedOn, ModifiedOn          -- Return the affected row so the caller can map it to a DTO
    FROM dbo.Teams WITH (NOLOCK)
    WHERE Id = @Id;
END
GO
```

- `CREATE OR ALTER` + `SET NOCOUNT ON`.
- **Reads always use `WITH (NOLOCK)`** (this shop's convention).
- Writes use `SYSUTCDATETIME()` (§1.2).
- Create/Update SPs end with a `SELECT` that returns the row (so the controller can map it directly to a response DTO).
- **Always use parameters (`@Param`); string-concatenating values into SQL is forbidden** (SQL injection).

### 6.3 Repository Pattern (Dapper)

```csharp
public class GoalRepository(IDbConnectionFactory connectionFactory)
{
    public async Task<Goal?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        using var connection = await connectionFactory.CreateOpenConnectionAsync(ct);
        var command = new CommandDefinition(
            StoredProcedureNames.GoalGetById,
            new { Id = id },
            commandType: CommandType.StoredProcedure,   // Always StoredProcedure
            cancellationToken: ct);
        return await connection.QuerySingleOrDefaultAsync<Goal>(command);
    }
}
```

- One repository per resource; `AddScoped`. `IDbConnectionFactory` is `AddSingleton`.
- `CommandType.StoredProcedure` + anonymous object parameters.
- Read → `QueryAsync` / `QuerySingleOrDefaultAsync`; write and return a row → `QuerySingleAsync`.
- **Enum parameters must be passed via `.ToString()`** (the DB stores `VARCHAR`), otherwise Dapper defaults to binding the enum as its underlying int. Reading a string field → Dapper automatically `Enum.Parse`s it.
- `DateOnly` is handled by `DateOnlyTypeHandler` (`SqlMapper.AddTypeHandler`, in `Program.cs`).

### 6.4 No FK constraints

- Tables **don't have FKs** (shop convention). Referential integrity is guaranteed by the flow where the **controller calls `GetById` on the parent resource before writing, and null → `NotFoundException` (404)** (see the various Create actions, e.g. `MembersController.CreateMember` checks the team first, `GoalsController` checks the member first). The SP itself assumes the FK has already been validated by the controller and doesn't repeat the exists-check.

### 6.5 Schema / Initialization

- SQL scripts live in `Data/Sql/`: `001_schema.sql` (DDL, idempotent via `IF OBJECT_ID ... IS NULL`), `002_procs.sql` (SPs, idempotent via `CREATE OR ALTER`), `003_seed.sql` (idempotent via `IF NOT EXISTS`).
- `DbInitializer` (Development startup + test fixture) creates the DB (master-scoped), then runs the three scripts in order (batched on `GO`). **No EF migrations.**

---

## 7. Test Writing Rules

### 7.1 Integration tests — Testcontainers-MSSQL

- `Microsoft.AspNetCore.Mvc.Testing` + `WebApplicationFactory<Program>`.
- **Uses `Testcontainers.MsSql` to spin up a real SQL Server 2022 container** (`platform: linux/amd64`), running real SPs. One container is shared (`ICollectionFixture` + `[Collection]`).
- The fixture runs the same `001/002/003` scripts; the factory overrides the connection string to point at the container. **Running tests requires Docker.**

### 7.2 Unit tests

- `tests/Unit/` — domain rules (`GoalStatusTransitions`), validators. Pure C#, no DB access.

### 7.3 Test naming

```csharp
[Fact]
public async Task Creates_goal_when_member_exists() { ... }
```

### 7.4 Test / Seed Data

- Seed data lives in `Data/Sql/003_seed.sql` (shared by Development + tests). Two teams, Engineering (Alice, Bob) / Design (Carol), each with one goal for today, **plus 2 backdated stale goals** (so the `GET /api/goals/stale?days=N` exercise has data to return).
- **Seed-only exception**: the seed is a one-time DB-side initialization script; for simplicity it uses `NEWID()` to generate demo data Ids and explicitly backfills past dates to create stale data. Both of these apply only to the seed — the real write paths still follow §1.1 (the app generates `Guid.NewGuid()` and passes it into the SP) and §1.2 (timestamps are written by the SP via `SYSUTCDATETIME()`).

---

## 8. Frontend Rules

- Calls the API using **relative paths**: `/api/...` (Vite proxy forwards to the backend).
- Vue 3 Composition API + `<script setup>`; typed API client (TS interfaces corresponding to backend record DTOs).
- Explicit loading / empty / error states; displays `ProblemDetails` on error.

---

## 9. Date Handling

- **Always `DateOnly`** (`GoalDate`), `DATE` on the DB side.
- Don't use `DateTime` for date filtering; use `DateOnly`.
- `DateOnly` ↔ MSSQL `date` is mapped by `DateOnlyTypeHandler` (Dapper automatically wires the nullable version).

---

## 10. Version Control and Git

- Uses the **classic `.sln`** format (not the `.slnx` default in .NET 10).
- **No EF tool manifest** (`dotnet ef` is gone). Schema/SPs are managed by `Data/Sql/*.sql` + `DbInitializer`.

---

## 11. Forbidden

| Forbidden | Reason / Use instead |
|------|------------|
| inline SQL / string-concatenating SQL in C# | Always go through a Stored Procedure (§6) |
| SQL parameters via string concatenation | Use `@Param` (prevents injection, §6.2) |
| `GETDATE()` / `DateTime.Now` | Use `SYSUTCDATETIME()` (§1.2), UTC throughout |
| Forgetting `WITH (NOLOCK)` on reads | This shop's read convention (§6.2) |
| FK constraints | No FKs; rely on SP exists-checks + 404 (§6.4) |
| SP name missing `_{Date}` or not bracket-quoted | Naming format + dots require brackets (§6.1) |
| Binding an enum into an SP without `.ToString()` | DB stores VARCHAR, must pass a string (§6.3) |
| DB-generated IDs | App-generated `Guid.NewGuid()` (§1.1) |
| `FluentValidation.AspNetCore` / hand-written validation in the controller | Custom `ValidationFilter` (§4) |
| controller return entity / hand-roll error JSON | DTO `ToResponse()` (§2.3) / typed exception + ProblemDetails (§5) |
| `!` null-forgiving suppression, AutoMapper, speculative layers | Honest nullable expression / explicit `ToResponse()` / rule of three |
