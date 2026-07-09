-- Idempotent seed for Development and tests: only runs when Teams is empty.
-- Two teams, three members, three "today" goals (matching the original
-- DbSeeder), plus two backdated STALE goals so GET /api/goals/stale?days=N
-- (built later by workshop participants) has something to find. Stale rows
-- write explicit backdated CreatedOn/ModifiedOn instead of SYSUTCDATETIME().

IF NOT EXISTS (SELECT 1 FROM dbo.Teams)
BEGIN
    DECLARE @EngineeringId UNIQUEIDENTIFIER = NEWID();
    DECLARE @DesignId UNIQUEIDENTIFIER = NEWID();

    DECLARE @AliceId UNIQUEIDENTIFIER = NEWID();
    DECLARE @BobId UNIQUEIDENTIFIER = NEWID();
    DECLARE @CarolId UNIQUEIDENTIFIER = NEWID();

    DECLARE @Now DATETIME2(3) = SYSUTCDATETIME();
    DECLARE @Today DATE = CAST(@Now AS DATE);

    INSERT INTO dbo.Teams (Id, Name, CreatedOn, ModifiedOn)
    VALUES
        (@EngineeringId, 'Engineering', @Now, NULL),
        (@DesignId, 'Design', @Now, NULL);

    INSERT INTO dbo.Members (Id, TeamId, DisplayName, Email, CreatedOn, ModifiedOn)
    VALUES
        (@AliceId, @EngineeringId, 'Alice Chen', 'alice.chen@example.com', @Now, NULL),
        (@BobId, @EngineeringId, 'Bob Nguyen', 'bob.nguyen@example.com', @Now, NULL),
        (@CarolId, @DesignId, 'Carol Diaz', 'carol.diaz@example.com', @Now, NULL);

    DECLARE @CheckoutGoalId UNIQUEIDENTIFIER = NEWID();
    DECLARE @CiGoalId UNIQUEIDENTIFIER = NEWID();
    DECLARE @IllustrationsGoalId UNIQUEIDENTIFIER = NEWID();
    DECLARE @StaleAuthGoalId UNIQUEIDENTIFIER = NEWID();
    DECLARE @StaleAdrGoalId UNIQUEIDENTIFIER = NEWID();

    DECLARE @SixDaysAgo DATETIME2(3) = DATEADD(DAY, -6, @Now);
    DECLARE @FourDaysAgo DATETIME2(3) = DATEADD(DAY, -4, @Now);

    INSERT INTO dbo.Goals (Id, MemberId, GoalDate, Title, Description, Status, CreatedOn, ModifiedOn)
    VALUES
        (@CheckoutGoalId, @AliceId, @Today, 'Ship checkout redesign', 'Finish the new checkout flow end to end', 'InProgress', @Now, NULL),
        (@CiGoalId, @BobId, @Today, 'Fix flaky CI pipeline', NULL, 'Planned', @Now, NULL),
        (@IllustrationsGoalId, @CarolId, @Today, 'Draft onboarding illustrations', NULL, 'Done', @Now, NULL),
        (@StaleAuthGoalId, @AliceId, DATEADD(DAY, -6, @Today), 'Migrate auth service', NULL, 'InProgress', @SixDaysAgo, @SixDaysAgo),
        (@StaleAdrGoalId, @BobId, DATEADD(DAY, -4, @Today), 'Write ADR for caching', NULL, 'Planned', @FourDaysAgo, @FourDaysAgo);

    INSERT INTO dbo.CheckIns (Id, GoalId, Note, ProgressPercent, CreatedOn)
    VALUES
        (NEWID(), @CheckoutGoalId, 'Implemented the cart summary component', 60, @Now);
END
GO
