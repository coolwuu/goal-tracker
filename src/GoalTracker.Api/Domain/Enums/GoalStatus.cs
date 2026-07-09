namespace GoalTracker.Api.Domain.Enums;

/// <summary>
/// Lifecycle status of a <see cref="Entities.Goal"/>.
/// </summary>
public enum GoalStatus
{
    Planned,
    InProgress,
    Done,
    Missed,
}
