using GoalTracker.Api.Common;
using GoalTracker.Api.Data.Repositories;
using GoalTracker.Api.Domain.Entities;
using GoalTracker.Api.Dtos.Teams;
using Microsoft.AspNetCore.Mvc;

namespace GoalTracker.Api.Controllers;

[ApiController]
[Route("api/teams")]
public class TeamsController(TeamRepository teamRepository) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<TeamResponse>> CreateTeam(CreateTeamRequest request, CancellationToken cancellationToken)
    {
        var team = await teamRepository.CreateAsync(request.Name, cancellationToken);

        return CreatedAtAction(nameof(GetTeam), new { id = team.Id }, team.ToResponse());
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TeamResponse>>> GetTeams(CancellationToken cancellationToken)
    {
        var teams = await teamRepository.GetAllAsync(cancellationToken);

        return teams.Select(t => t.ToResponse()).ToList();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TeamResponse>> GetTeam(Guid id, CancellationToken cancellationToken)
    {
        var team = await teamRepository.GetByIdAsync(id, cancellationToken)
            ?? throw NotFoundException.For<Team>(id);

        return team.ToResponse();
    }
}
