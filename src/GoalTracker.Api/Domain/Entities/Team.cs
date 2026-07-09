namespace GoalTracker.Api.Domain.Entities;

public class Team
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public DateTime CreatedOn { get; private set; } = DateTime.UtcNow;

    public DateTime? ModifiedOn { get; set; }

    public ICollection<Member> Members { get; init; } = new List<Member>();
}
