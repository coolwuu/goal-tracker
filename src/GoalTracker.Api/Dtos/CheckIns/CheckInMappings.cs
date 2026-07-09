using GoalTracker.Api.Domain.Entities;

namespace GoalTracker.Api.Dtos.CheckIns;

public static class CheckInMappings
{
    public static CheckInResponse ToResponse(this CheckIn checkIn) =>
        new(checkIn.Id, checkIn.GoalId, checkIn.Note, checkIn.ProgressPercent, checkIn.CreatedOn);
}
