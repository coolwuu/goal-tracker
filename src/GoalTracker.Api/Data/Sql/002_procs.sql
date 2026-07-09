-- GoalTracker stored procedures. Named [dbo].[GoalTracker_{Module}_{Function}_2026.07.09].
-- CREATE OR ALTER keeps this script idempotent/re-runnable on every app boot and
-- test-fixture setup. Reads use WITH (NOLOCK) (shop convention for this app).
-- Every Create/Update SP writes CreatedOn/ModifiedOn via SYSUTCDATETIME() and
-- returns the affected row via a trailing SELECT so the caller can map straight
-- to its response DTO.

-- ============================= Team =============================

CREATE OR ALTER PROCEDURE [dbo].[GoalTracker_Team_Create_2026.07.09]
    @Id UNIQUEIDENTIFIER,
    @Name NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Teams (Id, Name, CreatedOn, ModifiedOn)
    VALUES (@Id, @Name, SYSUTCDATETIME(), NULL);

    SELECT Id, Name, CreatedOn, ModifiedOn
    FROM dbo.Teams WITH (NOLOCK)
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[GoalTracker_Team_GetAll_2026.07.09]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Name, CreatedOn, ModifiedOn
    FROM dbo.Teams WITH (NOLOCK)
    ORDER BY Name;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[GoalTracker_Team_GetById_2026.07.09]
    @Id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Name, CreatedOn, ModifiedOn
    FROM dbo.Teams WITH (NOLOCK)
    WHERE Id = @Id;
END
GO

-- ============================ Member =============================

CREATE OR ALTER PROCEDURE [dbo].[GoalTracker_Member_Create_2026.07.09]
    @Id UNIQUEIDENTIFIER,
    @TeamId UNIQUEIDENTIFIER,
    @DisplayName NVARCHAR(200),
    @Email NVARCHAR(320)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Members (Id, TeamId, DisplayName, Email, CreatedOn, ModifiedOn)
    VALUES (@Id, @TeamId, @DisplayName, @Email, SYSUTCDATETIME(), NULL);

    SELECT Id, TeamId, DisplayName, Email, CreatedOn, ModifiedOn
    FROM dbo.Members WITH (NOLOCK)
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[GoalTracker_Member_GetByTeam_2026.07.09]
    @TeamId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, TeamId, DisplayName, Email, CreatedOn, ModifiedOn
    FROM dbo.Members WITH (NOLOCK)
    WHERE TeamId = @TeamId
    ORDER BY DisplayName;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[GoalTracker_Member_GetById_2026.07.09]
    @Id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, TeamId, DisplayName, Email, CreatedOn, ModifiedOn
    FROM dbo.Members WITH (NOLOCK)
    WHERE Id = @Id;
END
GO

-- ============================= Goal ==============================

CREATE OR ALTER PROCEDURE [dbo].[GoalTracker_Goal_Create_2026.07.09]
    @Id UNIQUEIDENTIFIER,
    @MemberId UNIQUEIDENTIFIER,
    @GoalDate DATE,
    @Title NVARCHAR(300),
    @Description NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Goals (Id, MemberId, GoalDate, Title, Description, Status, CreatedOn, ModifiedOn)
    VALUES (@Id, @MemberId, @GoalDate, @Title, @Description, 'Planned', SYSUTCDATETIME(), NULL);

    SELECT Id, MemberId, GoalDate, Title, Description, Status, CreatedOn, ModifiedOn
    FROM dbo.Goals WITH (NOLOCK)
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[GoalTracker_Goal_GetByMember_2026.07.09]
    @MemberId UNIQUEIDENTIFIER,
    @GoalDate DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, MemberId, GoalDate, Title, Description, Status, CreatedOn, ModifiedOn
    FROM dbo.Goals WITH (NOLOCK)
    WHERE MemberId = @MemberId
      AND (@GoalDate IS NULL OR GoalDate = @GoalDate)
    ORDER BY GoalDate;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[GoalTracker_Goal_GetById_2026.07.09]
    @Id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, MemberId, GoalDate, Title, Description, Status, CreatedOn, ModifiedOn
    FROM dbo.Goals WITH (NOLOCK)
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[GoalTracker_Goal_Update_2026.07.09]
    @Id UNIQUEIDENTIFIER,
    @Title NVARCHAR(300),
    @Description NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Goals
    SET Title = @Title,
        Description = @Description,
        ModifiedOn = SYSUTCDATETIME()
    WHERE Id = @Id;

    SELECT Id, MemberId, GoalDate, Title, Description, Status, CreatedOn, ModifiedOn
    FROM dbo.Goals WITH (NOLOCK)
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[GoalTracker_Goal_UpdateStatus_2026.07.09]
    @Id UNIQUEIDENTIFIER,
    @Status VARCHAR(20),
    @ExpectedFrom VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    -- Optimistic concurrency guard: only move the status if it is still the value the
    -- caller validated against (GoalStatusTransitions runs in C# before this). If a
    -- concurrent request already changed it, 0 rows update — preventing e.g. a terminal
    -- Done goal from moving backward. The caller detects the no-op via the returned Status.
    UPDATE dbo.Goals
    SET Status = @Status,
        ModifiedOn = SYSUTCDATETIME()
    WHERE Id = @Id AND Status = @ExpectedFrom;

    SELECT Id, MemberId, GoalDate, Title, Description, Status, CreatedOn, ModifiedOn
    FROM dbo.Goals WITH (NOLOCK)
    WHERE Id = @Id;
END
GO

-- ============================ CheckIn =============================

CREATE OR ALTER PROCEDURE [dbo].[GoalTracker_CheckIn_Create_2026.07.09]
    @Id UNIQUEIDENTIFIER,
    @GoalId UNIQUEIDENTIFIER,
    @Note NVARCHAR(MAX),
    @ProgressPercent INT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.CheckIns (Id, GoalId, Note, ProgressPercent, CreatedOn)
    VALUES (@Id, @GoalId, @Note, @ProgressPercent, SYSUTCDATETIME());

    SELECT Id, GoalId, Note, ProgressPercent, CreatedOn
    FROM dbo.CheckIns WITH (NOLOCK)
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[GoalTracker_CheckIn_GetByGoal_2026.07.09]
    @GoalId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, GoalId, Note, ProgressPercent, CreatedOn
    FROM dbo.CheckIns WITH (NOLOCK)
    WHERE GoalId = @GoalId
    ORDER BY CreatedOn;
END
GO

-- =========================== Overview =============================
-- Three result sets for QueryMultiple: Teams, Members, and Goals-for-date.
-- C# assembles the nested team -> members -> that member's goals-for-date
-- shape (members with no goal that day still appear, with an empty list).

CREATE OR ALTER PROCEDURE [dbo].[GoalTracker_Overview_GetByDate_2026.07.09]
    @Date DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Name, CreatedOn, ModifiedOn
    FROM dbo.Teams WITH (NOLOCK)
    ORDER BY Name;

    SELECT Id, TeamId, DisplayName, Email, CreatedOn, ModifiedOn
    FROM dbo.Members WITH (NOLOCK)
    ORDER BY DisplayName;

    SELECT Id, MemberId, GoalDate, Title, Description, Status, CreatedOn, ModifiedOn
    FROM dbo.Goals WITH (NOLOCK)
    WHERE GoalDate = @Date
    ORDER BY Title;
END
GO
