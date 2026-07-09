using GoalTracker.Api.Domain.Enums;

namespace GoalTracker.Api.Common;

/// <summary>
/// Thrown when a goal status change violates the allowed transition rules
/// in <see cref="Domain.GoalStatusTransitions"/>. Handled centrally by
/// <see cref="GlobalExceptionHandler"/> and mapped to a 422 ProblemDetails response.
/// </summary>
public sealed class InvalidStatusTransitionException : Exception
{
    public InvalidStatusTransitionException(GoalStatus from, GoalStatus to)
        : base($"Cannot transition goal status from '{from}' to '{to}'.")
    {
    }
}
