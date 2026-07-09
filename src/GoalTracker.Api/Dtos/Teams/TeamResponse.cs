namespace GoalTracker.Api.Dtos.Teams;

public record TeamResponse(Guid Id, string Name, DateTime CreatedOn, DateTime? ModifiedOn);
