namespace GoalTracker.Api.Data;

/// <summary>
/// Fully-qualified, bracket-quoted stored procedure names. Bracketed because the
/// naming convention embeds dots (GoalTracker_{Module}_{Function}_2026.07.09) -
/// unbracketed, SqlCommand would try to parse those dots as multi-part
/// identifier separators.
/// </summary>
internal static class StoredProcedureNames
{
    private const string Suffix = "2026.07.09";

    public const string TeamCreate = "[dbo].[GoalTracker_Team_Create_" + Suffix + "]";
    public const string TeamGetAll = "[dbo].[GoalTracker_Team_GetAll_" + Suffix + "]";
    public const string TeamGetById = "[dbo].[GoalTracker_Team_GetById_" + Suffix + "]";

    public const string MemberCreate = "[dbo].[GoalTracker_Member_Create_" + Suffix + "]";
    public const string MemberGetByTeam = "[dbo].[GoalTracker_Member_GetByTeam_" + Suffix + "]";
    public const string MemberGetById = "[dbo].[GoalTracker_Member_GetById_" + Suffix + "]";

    public const string GoalCreate = "[dbo].[GoalTracker_Goal_Create_" + Suffix + "]";
    public const string GoalGetByMember = "[dbo].[GoalTracker_Goal_GetByMember_" + Suffix + "]";
    public const string GoalGetById = "[dbo].[GoalTracker_Goal_GetById_" + Suffix + "]";
    public const string GoalUpdate = "[dbo].[GoalTracker_Goal_Update_" + Suffix + "]";
    public const string GoalUpdateStatus = "[dbo].[GoalTracker_Goal_UpdateStatus_" + Suffix + "]";

    public const string CheckInCreate = "[dbo].[GoalTracker_CheckIn_Create_" + Suffix + "]";
    public const string CheckInGetByGoal = "[dbo].[GoalTracker_CheckIn_GetByGoal_" + Suffix + "]";

    public const string OverviewGetByDate = "[dbo].[GoalTracker_Overview_GetByDate_" + Suffix + "]";
}
