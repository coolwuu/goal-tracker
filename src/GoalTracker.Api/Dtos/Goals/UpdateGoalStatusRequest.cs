using GoalTracker.Api.Domain.Enums;

namespace GoalTracker.Api.Dtos.Goals;

public record UpdateGoalStatusRequest(GoalStatus Status);
