using GoalTracker.Api.Domain.Entities;

namespace GoalTracker.Api.Dtos.Teams;

public static class TeamMappings
{
    public static TeamResponse ToResponse(this Team team) =>
        new(team.Id, team.Name, team.CreatedOn, team.ModifiedOn);
}
