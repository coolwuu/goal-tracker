namespace GoalTracker.Api.Common;

/// <summary>
/// Thrown when a requested entity, or a parent referenced by a route,
/// does not exist. Handled centrally by <see cref="GlobalExceptionHandler"/>
/// and mapped to a 404 ProblemDetails response.
/// </summary>
public sealed class NotFoundException : Exception
{
    public NotFoundException(string message)
        : base(message)
    {
    }

    public static NotFoundException For<TEntity>(Guid id) =>
        new($"{typeof(TEntity).Name} with id '{id}' was not found.");
}
