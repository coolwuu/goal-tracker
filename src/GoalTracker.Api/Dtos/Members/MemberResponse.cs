namespace GoalTracker.Api.Dtos.Members;

public record MemberResponse(
    Guid Id,
    Guid TeamId,
    string DisplayName,
    string Email,
    DateTime CreatedOn,
    DateTime? ModifiedOn);
