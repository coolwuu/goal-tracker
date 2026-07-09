namespace GoalTracker.Api.Dtos.CheckIns;

public record CheckInResponse(Guid Id, Guid GoalId, string Note, int ProgressPercent, DateTime CreatedOn);
