namespace GoalTracker.Api.Dtos.Overview;

public record OverviewMemberResponse(Guid MemberId, string DisplayName, IReadOnlyList<OverviewGoalResponse> Goals);
