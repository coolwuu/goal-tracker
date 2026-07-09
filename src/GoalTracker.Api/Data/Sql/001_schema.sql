-- GoalTracker schema. Idempotent: safe to run against a database that already
-- has these objects (Development startup and the test fixture both run this on
-- every boot). No FK constraints (shop convention) - referential integrity for
-- MemberId/TeamId/GoalId is app-enforced via the SPs' exists-checks.

IF OBJECT_ID('dbo.Teams', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Teams
    (
        Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        Name NVARCHAR(200) NOT NULL,
        CreatedOn DATETIME2(3) NOT NULL,
        ModifiedOn DATETIME2(3) NULL
    );

    CREATE UNIQUE INDEX UX_Teams_Name ON dbo.Teams (Name);
END
GO

IF OBJECT_ID('dbo.Members', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Members
    (
        Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        TeamId UNIQUEIDENTIFIER NOT NULL,
        DisplayName NVARCHAR(200) NOT NULL,
        Email NVARCHAR(320) NOT NULL,
        CreatedOn DATETIME2(3) NOT NULL,
        ModifiedOn DATETIME2(3) NULL
    );

    CREATE UNIQUE INDEX UX_Members_Email ON dbo.Members (Email);
END
GO

IF OBJECT_ID('dbo.Goals', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Goals
    (
        Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        MemberId UNIQUEIDENTIFIER NOT NULL,
        GoalDate DATE NOT NULL,
        Title NVARCHAR(300) NOT NULL,
        Description NVARCHAR(MAX) NULL,
        Status VARCHAR(20) NOT NULL,
        CreatedOn DATETIME2(3) NOT NULL,
        ModifiedOn DATETIME2(3) NULL
    );
END
GO

IF OBJECT_ID('dbo.CheckIns', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CheckIns
    (
        Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        GoalId UNIQUEIDENTIFIER NOT NULL,
        Note NVARCHAR(MAX) NOT NULL,
        ProgressPercent INT NOT NULL,
        CreatedOn DATETIME2(3) NOT NULL
    );
END
GO
