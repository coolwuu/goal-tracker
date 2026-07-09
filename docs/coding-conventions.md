# Coding Conventions

> 本檔定義所有程式碼的撰寫慣例。**不寫下來就靠記憶，agent 必踩地雷。**
> 規則來源：`goal-tracker/CLAUDE.md` 拆出 + `Program.cs` + codebase 實際模式。
> Stack：.NET 8 API · **Dapper + SQL Server 2022** · **所有資料存取走 Stored Procedure** · Vue 3 SPA。

---

## 1. Entity 撰寫規則

### 1.1 Primary Key

- 一律 `Guid`（DB 端 `UNIQUEIDENTIFIER`），在**應用層**生成：`= Guid.NewGuid()`。
- 永不使用 DB-generated（no `NEWID()` default 在 table、no identity）。App 生 Id、傳進 SP。
- 只有 getter：`public Guid Id { get; private set; } = Guid.NewGuid();`

### 1.2 時間戳記

| 欄位 | 型別 | 由誰寫 |
|------|------|--------|
| `CreatedOn` | `DateTime` (`DATETIME2(3)`) | **SP 於 INSERT 時 `SYSUTCDATETIME()`** |
| `ModifiedOn` | `DateTime?` | **SP 於 UPDATE 時 `SYSUTCDATETIME()`**；null 直到第一次編輯 |

**時間戳一律由 SP 用 `SYSUTCDATETIME()`（UTC）寫入。禁止 `GETDATE()`（本地時區）、禁止在 C# 用 `DateTime.Now`。** 全域統一 UTC。（seed 腳本例外：為了製造「stale」資料，會顯式回填過去日期。）

### 1.3 實體屬性

- `string` 無條件初始化為 `= string.Empty`，永不 null（nullable reference types 開啟）。
- `string?` 只用於真正可為 null 的欄位（如 `Description`）。
- `Guid` 外鍵用 `Guid` 不加 `?`（required relationship）；optional relationship 才加 `?`。
- Navigation property 用 `init`：`public Member? Member { get; init; }`（Dapper 讀取後由 repository 手動填。）

### 1.4 集合初始化

```csharp
public ICollection<CheckIn> CheckIns { get; init; } = new List<CheckIn>();
```

---

## 2. DTO 撰寫規則

### 2.1 一律用 `record`

```csharp
// Response
public record GoalResponse(
    Guid Id, Guid MemberId, DateOnly GoalDate, string Title,
    string? Description, GoalStatus Status, DateTime CreatedOn, DateTime? ModifiedOn);

// Request
public record CreateGoalRequest(DateOnly GoalDate, string Title, string? Description);
```

### 2.2 不用 AutoMapper

映射只用顯式的 `ToResponse()` 擴充方法（放 `Dtos/<Resource>/*Mappings.cs`）。

### 2.3 實體永遠不離開 controller

- Controller 回傳 `GoalResponse`（record），不回傳 `Goal`（entity）。
- **Dapper 從 SP 讀出的 row 也不直接回傳** —— 先落成 entity/record，再 `ToResponse()`。

---

## 3. Controller 撰寫規則

### 3.1 結構

- 一個 resource 一個 controller 檔案。
- Constructor injection **repository**（不是 DbContext，已無 EF）：
  ```csharp
  public class GoalsController(GoalRepository goals, MemberRepository members) : ControllerBase { ... }
  ```
- 每個 action 回傳 `ActionResult<T>`；最後一個參數 `CancellationToken cancellationToken`，一路傳到 repository / SP。

### 3.2 HTTP 方法

| 動作 | 方法 | 狀態碼 |
|------|------|--------|
| Create | `HttpPost` | `201 Created` + `CreatedAtAction` |
| Read (by ID) | `HttpGet` | `200 OK` |
| Read (list) | `HttpGet` | `200 OK` + `IReadOnlyList<T>` |
| Update | `HttpPut` | `200 OK` |
| Status change | `HttpPatch` | `200 OK` |

### 3.3 Controller 要保持薄

- 僅：validate（見 §4）→ orchestrate（呼叫 repository）→ map to DTO（§2.2）。
- 不寫 business rule；規則在 `Domain/`（如 `GoalStatusTransitions`）。狀態轉移在呼叫 SP **之前**於 C# 檢查。
- 不 catch exception 做流程控制；throw typed exception（§5），交給 `GlobalExceptionHandler`。

---

## 4. Validation

### 4.1 一個 request 一個 FluentValidation validator

```csharp
public sealed class CreateGoalRequestValidator : AbstractValidator<CreateGoalRequest>
{
    public CreateGoalRequestValidator() => RuleFor(x => x.Title).NotEmpty().MaximumLength(300);
}
```

### 4.2 由 `ValidationFilter` 自動執行 → `400 application/problem+json`

- `ValidationFilter`（`Program.cs` 全域註冊）在 action 執行前跑對應 validator，失敗即短路回 400 + field-level errors。
- 用 `builder.Services.AddValidatorsFromAssemblyContaining<Program>()` 自動註冊。

### 4.3 禁止在 controller 手寫 validation

- 不在 action 內 `if (x < 1) return BadRequest(...)`。驗證一律走 validator + `ValidationFilter`。
- **禁止** `FluentValidation.AspNetCore`（deprecated）——用本專案的 custom `ValidationFilter`。

---

## 5. Errors

### 5.1 用 typed exception，別 hand-roll error JSON

- 找不到（含 route 上的 parent 不存在）：`throw NotFoundException.For<T>(id);`
- 非法狀態轉移：`throw new InvalidStatusTransitionException(from, to);`

### 5.2 狀態碼映射（`GlobalExceptionHandler` 集中處理）

| Exception | 狀態碼 |
|-----------|--------|
| `NotFoundException` | **404** |
| `InvalidStatusTransitionException` | **422** |
| 其他未處理 | **500**（記 log，不外洩細節） |

### 5.3 全部走 `ProblemDetails`（RFC 7807）

- `AddProblemDetails()` + `IExceptionHandler`。Controller 從不自行組錯誤 JSON、從不自己設狀態碼。

---

## 6. 資料存取 — Dapper + Stored Procedures

> **鐵則：所有 DB 存取一律經 Stored Procedure。** C# 裡不出現 inline SQL、不字串拼 SQL。

### 6.1 SP 命名

- 格式：**`[dbo].[GoalTracker_{Module}_{Function}_{Date}]`**，Date = 該 SP 的建立日（`YYYY.MM.DD`，用點），例：`[dbo].[GoalTracker_Team_AddMember_2026.01.02]`。
- Module ∈ {Team, Member, Goal, CheckIn, Overview}。
- C# 端集中放常數：`Data/StoredProcedureNames.cs`。名稱含點，呼叫時**一律 bracket-quote**（`[dbo].[...]`），否則 `SqlCommand` 會把點當多段識別字分隔。

### 6.2 SP 撰寫慣例

```sql
CREATE OR ALTER PROCEDURE [dbo].[GoalTracker_Team_Create_2026.07.09]
    @Id UNIQUEIDENTIFIER,
    @Name NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Teams (Id, Name, CreatedOn, ModifiedOn)
    VALUES (@Id, @Name, SYSUTCDATETIME(), NULL);   -- 時間戳由 SP 寫，不由 app 傳

    SELECT Id, Name, CreatedOn, ModifiedOn          -- 回傳 affected row 讓 caller 映射 DTO
    FROM dbo.Teams WITH (NOLOCK)
    WHERE Id = @Id;
END
GO
```

- `CREATE OR ALTER` + `SET NOCOUNT ON`。
- **讀取一律 `WITH (NOLOCK)`**（本 shop 慣例）。
- 寫入用 `SYSUTCDATETIME()`（§1.2）。
- Create/Update SP 尾端 `SELECT` 回傳該 row（讓 controller 直接映射 response DTO）。
- **一律用參數（`@Param`）；禁止把值字串拼進 SQL**（SQL injection）。

### 6.3 Repository 模式（Dapper）

```csharp
public class GoalRepository(IDbConnectionFactory connectionFactory)
{
    public async Task<Goal?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        using var connection = await connectionFactory.CreateOpenConnectionAsync(ct);
        var command = new CommandDefinition(
            StoredProcedureNames.GoalGetById,
            new { Id = id },
            commandType: CommandType.StoredProcedure,   // 一律 StoredProcedure
            cancellationToken: ct);
        return await connection.QuerySingleOrDefaultAsync<Goal>(command);
    }
}
```

- 一個 resource 一個 repository；`AddScoped`。`IDbConnectionFactory` 是 `AddSingleton`。
- `CommandType.StoredProcedure` + 匿名物件參數。
- 讀 → `QueryAsync` / `QuerySingleOrDefaultAsync`；寫並回 row → `QuerySingleAsync`。
- **enum 參數要用 `.ToString()` 傳**（DB 存 `VARCHAR`），否則 Dapper 預設把 enum 綁成底層 int。讀取字串欄位 → Dapper 自動 `Enum.Parse`。
- `DateOnly` 由 `DateOnlyTypeHandler`（`SqlMapper.AddTypeHandler`，在 `Program.cs`）處理。

### 6.4 沒有 FK constraint

- Table **不建 FK**（shop 慣例）。referential integrity 由 **controller 在寫入前先 `GetById` 父資源、null → `NotFoundException`（404）** 的流程保證（見各 Create action，如 `MembersController.CreateMember` 先查 team、`GoalsController` 先查 member）。SP 本身假設 FK 已由 controller 驗過，不重複做 exists-check。

### 6.5 Schema / 初始化

- SQL 腳本放 `Data/Sql/`：`001_schema.sql`（DDL，`IF OBJECT_ID ... IS NULL` 冪等）、`002_procs.sql`（SP，`CREATE OR ALTER` 冪等）、`003_seed.sql`（`IF NOT EXISTS` 冪等）。
- `DbInitializer`（Development 啟動 + 測試 fixture）建 DB（master-scoped）後依序跑三個腳本（依 `GO` 切批次）。**無 EF migration。**

---

## 7. 測試撰寫規則

### 7.1 Integration tests — Testcontainers-MSSQL

- `Microsoft.AspNetCore.Mvc.Testing` + `WebApplicationFactory<Program>`。
- **用 `Testcontainers.MsSql` 起真的 SQL Server 2022 容器**（`platform: linux/amd64`），跑真 SP。共用一個容器（`ICollectionFixture` + `[Collection]`）。
- fixture 跑同一份 `001/002/003` 腳本；factory 覆寫 connection string 指向容器。**跑測試需要 Docker。**

### 7.2 Unit tests

- `tests/Unit/` — domain 規則（`GoalStatusTransitions`）、validator。純 C#，不碰 DB。

### 7.3 Test naming

```csharp
[Fact]
public async Task Creates_goal_when_member_exists() { ... }
```

### 7.4 測試/seed 資料

- seed 在 `Data/Sql/003_seed.sql`（Development + 測試共用）。兩隊 Engineering (Alice, Bob) / Design (Carol)，各一個今天的 goal，**外加 2 個 backdated stale goal**（供 `GET /api/goals/stale?days=N` 練習有資料可回）。
- **Seed 專屬例外**：seed 是 DB 端一次性初始化腳本，為求簡潔用 `NEWID()` 生示範資料的 Id、並顯式回填過去日期造 stale 資料。這兩點僅限 seed——正式寫入路徑仍守 §1.1（app 生 `Guid.NewGuid()` 傳進 SP）與 §1.2（時間戳由 SP `SYSUTCDATETIME()` 寫入）。

---

## 8. Frontend 規則

- 使用 **相對路徑** 調用 API：`/api/...`（Vite proxy 轉到後端）。
- Vue 3 Composition API + `<script setup>`；typed API client（TS interface 對應後端 record DTO）。
- 明確的 loading / empty / error 狀態；錯誤時顯示 `ProblemDetails`。

---

## 9. 日期處理

- **一律 `DateOnly`**（`GoalDate`），DB 端 `DATE`。
- 不用 `DateTime` 過濾日期；用 `DateOnly`。
- `DateOnly` ↔ MSSQL `date` 由 `DateOnlyTypeHandler` 映射（Dapper 自動 wire nullable 版）。

---

## 10. 版本控制與 Git

- 使用 **經典 `.sln`** 格式（非 .NET 10 預設的 `.slnx`）。
- **無 EF tool manifest**（已無 `dotnet ef`）。schema/SP 由 `Data/Sql/*.sql` + `DbInitializer` 管理。

---

## 11. 禁止事項

| 禁止 | 原因 / 改用 |
|------|------------|
| inline SQL / 在 C# 拼 SQL 字串 | 一律走 Stored Procedure（§6） |
| SQL 參數用字串拼接 | 用 `@Param`（防 injection，§6.2） |
| `GETDATE()` / `DateTime.Now` | 用 `SYSUTCDATETIME()`（§1.2），全域 UTC |
| 讀取忘了 `WITH (NOLOCK)` | 本 shop 讀取慣例（§6.2） |
| FK constraint | 不建 FK，靠 SP exists-check + 404（§6.4） |
| SP 名沒帶 `_{Date}` 或沒 bracket-quote | 命名格式 + 點需 bracket（§6.1） |
| enum 綁進 SP 沒 `.ToString()` | DB 存 VARCHAR，需傳字串（§6.3） |
| DB-generated IDs | app-generated `Guid.NewGuid()`（§1.1） |
| `FluentValidation.AspNetCore` / controller 手寫 validation | custom `ValidationFilter`（§4） |
| controller return entity / hand-roll error JSON | DTO `ToResponse()`（§2.3）/ typed exception + ProblemDetails（§5） |
| `!` 空值省略、AutoMapper、Speculative layers | nullable 誠實表達 / 顯式 `ToResponse()` / rule of three |
