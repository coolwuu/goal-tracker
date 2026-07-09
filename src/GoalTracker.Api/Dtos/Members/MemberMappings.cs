using GoalTracker.Api.Domain.Entities;

namespace GoalTracker.Api.Dtos.Members;

public static class MemberMappings
{
    public static MemberResponse ToResponse(this Member member) =>
        new(member.Id, member.TeamId, member.DisplayName, member.Email, member.CreatedOn, member.ModifiedOn);
}
