namespace GoalTracker.Api.Domain.Entities;

/// <summary>
/// Append-only progress note against a <see cref="Goal"/>. Check-ins are never
/// edited or deleted, so there is no ModifiedOn column.
/// </summary>
public class CheckIn
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid GoalId { get; set; }

    public Goal? Goal { get; init; }

    public string Note { get; set; } = string.Empty;

    public int ProgressPercent { get; set; }

    public DateTime CreatedOn { get; private set; } = DateTime.UtcNow;
}
