using GoalTracker.Api.Domain.Entities;

namespace GoalTracker.Api.Dtos.Overview;

public static class OverviewMappings
{
    public static OverviewGoalResponse ToOverviewResponse(this Goal goal) =>
        new(goal.Id, goal.Title, goal.Status);

    public static OverviewMemberResponse ToOverviewResponse(this Member member) =>
        new(member.Id, member.DisplayName, member.Goals.Select(g => g.ToOverviewResponse()).ToList());

    public static OverviewTeamResponse ToOverviewResponse(this Team team) =>
        new(team.Id, team.Name, team.Members.Select(m => m.ToOverviewResponse()).ToList());
}
