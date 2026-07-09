using GoalTracker.Api.Domain.Enums;

namespace GoalTracker.Api.Dtos.Overview;

public record OverviewGoalResponse(Guid GoalId, string Title, GoalStatus Status);
