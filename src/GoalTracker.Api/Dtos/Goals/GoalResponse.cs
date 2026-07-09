using GoalTracker.Api.Domain.Enums;

namespace GoalTracker.Api.Dtos.Goals;

public record GoalResponse(
    Guid Id,
    Guid MemberId,
    DateOnly GoalDate,
    string Title,
    string? Description,
    GoalStatus Status,
    DateTime CreatedOn,
    DateTime? ModifiedOn);
