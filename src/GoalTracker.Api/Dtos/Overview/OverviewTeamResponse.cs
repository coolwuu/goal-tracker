namespace GoalTracker.Api.Dtos.Overview;

public record OverviewTeamResponse(Guid TeamId, string TeamName, IReadOnlyList<OverviewMemberResponse> Members);
