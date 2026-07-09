namespace GoalTracker.Api.Dtos.Goals;

public record CreateGoalRequest(DateOnly GoalDate, string Title, string? Description);
