using GoalTracker.Api.Data.Repositories;
using GoalTracker.Api.Dtos.Overview;
using Microsoft.AspNetCore.Mvc;

namespace GoalTracker.Api.Controllers;

/// <summary>
/// Read-only manager view: every team, with all its members, and each member's
/// goals for a given date (members with no goal that day still appear, with an
/// empty goals list). Detail list only - no aggregate stats here by design.
/// </summary>
[ApiController]
[Route("api/overview")]
public class OverviewController(OverviewRepository overviewRepository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OverviewTeamResponse>>> GetOverview(
        [FromQuery] DateOnly? date, CancellationToken cancellationToken)
    {
        var overviewDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow);

        var teams = await overviewRepository.GetByDateAsync(overviewDate, cancellationToken);

        return teams.Select(t => t.ToOverviewResponse()).ToList();
    }
}
