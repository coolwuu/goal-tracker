using GoalTracker.Api.Domain.Enums;

namespace GoalTracker.Api.Domain.Entities;

public class Goal
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid MemberId { get; set; }

    public Member? Member { get; init; }

    public DateOnly GoalDate { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public GoalStatus Status { get; set; } = GoalStatus.Planned;

    public DateTime CreatedOn { get; private set; } = DateTime.UtcNow;

    public DateTime? ModifiedOn { get; set; }

    public ICollection<CheckIn> CheckIns { get; init; } = new List<CheckIn>();
}
