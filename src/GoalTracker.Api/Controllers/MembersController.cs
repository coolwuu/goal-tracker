using GoalTracker.Api.Common;
using GoalTracker.Api.Data.Repositories;
using GoalTracker.Api.Domain.Entities;
using GoalTracker.Api.Dtos.Members;
using Microsoft.AspNetCore.Mvc;

namespace GoalTracker.Api.Controllers;

[ApiController]
[Route("api")]
public class MembersController(TeamRepository teamRepository, MemberRepository memberRepository) : ControllerBase
{
    [HttpPost("teams/{teamId:guid}/members")]
    public async Task<ActionResult<MemberResponse>> CreateMember(
        Guid teamId, CreateMemberRequest request, CancellationToken cancellationToken)
    {
        _ = await teamRepository.GetByIdAsync(teamId, cancellationToken) ?? throw NotFoundException.For<Team>(teamId);

        var member = await memberRepository.CreateAsync(teamId, request.DisplayName, request.Email, cancellationToken);

        return CreatedAtAction(nameof(GetMember), new { id = member.Id }, member.ToResponse());
    }

    [HttpGet("teams/{teamId:guid}/members")]
    public async Task<ActionResult<IReadOnlyList<MemberResponse>>> GetMembersForTeam(
        Guid teamId, CancellationToken cancellationToken)
    {
        _ = await teamRepository.GetByIdAsync(teamId, cancellationToken) ?? throw NotFoundException.For<Team>(teamId);

        var members = await memberRepository.GetByTeamAsync(teamId, cancellationToken);

        return members.Select(m => m.ToResponse()).ToList();
    }

    [HttpGet("members/{id:guid}")]
    public async Task<ActionResult<MemberResponse>> GetMember(Guid id, CancellationToken cancellationToken)
    {
        var member = await memberRepository.GetByIdAsync(id, cancellationToken)
            ?? throw NotFoundException.For<Member>(id);

        return member.ToResponse();
    }
}
