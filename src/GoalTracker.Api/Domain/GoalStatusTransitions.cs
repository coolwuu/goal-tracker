using GoalTracker.Api.Domain.Enums;

namespace GoalTracker.Api.Domain;

/// <summary>
/// Encodes the allowed <see cref="GoalStatus"/> transitions.
/// Kept as a single source of truth so the rule is enforced consistently
/// wherever a goal's status can change.
/// </summary>
public static class GoalStatusTransitions
{
    private static readonly Dictionary<GoalStatus, GoalStatus[]> Allowed = new()
    {
        [GoalStatus.Planned] = [GoalStatus.InProgress, GoalStatus.Done, GoalStatus.Missed],
        [GoalStatus.InProgress] = [GoalStatus.Done, GoalStatus.Missed],
        [GoalStatus.Done] = [],
        [GoalStatus.Missed] = [],
    };

    public static bool IsAllowed(GoalStatus from, GoalStatus to) =>
        Allowed.TryGetValue(from, out var targets) && targets.Contains(to);
}
