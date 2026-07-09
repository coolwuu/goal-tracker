namespace GoalTracker.Api.Domain.Entities;

public class Member
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid TeamId { get; set; }

    public Team? Team { get; init; }

    public string DisplayName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public DateTime CreatedOn { get; private set; } = DateTime.UtcNow;

    public DateTime? ModifiedOn { get; set; }

    public ICollection<Goal> Goals { get; init; } = new List<Goal>();
}
