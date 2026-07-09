using GoalTracker.Api.Common;
using GoalTracker.Api.Data.Repositories;
using GoalTracker.Api.Domain.Entities;
using GoalTracker.Api.Dtos.CheckIns;
using Microsoft.AspNetCore.Mvc;

namespace GoalTracker.Api.Controllers;

[ApiController]
[Route("api/goals/{goalId:guid}/checkins")]
public class CheckInsController(GoalRepository goalRepository, CheckInRepository checkInRepository) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CheckInResponse>> CreateCheckIn(
        Guid goalId, CreateCheckInRequest request, CancellationToken cancellationToken)
    {
        _ = await goalRepository.GetByIdAsync(goalId, cancellationToken) ?? throw NotFoundException.For<Goal>(goalId);

        var checkIn = await checkInRepository.CreateAsync(goalId, request.Note, request.ProgressPercent, cancellationToken);

        return CreatedAtAction(nameof(GetCheckIns), new { goalId }, checkIn.ToResponse());
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CheckInResponse>>> GetCheckIns(
        Guid goalId, CancellationToken cancellationToken)
    {
        _ = await goalRepository.GetByIdAsync(goalId, cancellationToken) ?? throw NotFoundException.For<Goal>(goalId);

        var checkIns = await checkInRepository.GetByGoalAsync(goalId, cancellationToken);

        return checkIns.Select(c => c.ToResponse()).ToList();
    }
}
