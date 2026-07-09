using GoalTracker.Api.Domain.Entities;

namespace GoalTracker.Api.Dtos.Goals;

public static class GoalMappings
{
    public static GoalResponse ToResponse(this Goal goal) =>
        new(goal.Id, goal.MemberId, goal.GoalDate, goal.Title, goal.Description, goal.Status, goal.CreatedOn, goal.ModifiedOn);
}
