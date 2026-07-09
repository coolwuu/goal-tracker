using GoalTracker.Api.Common;
using GoalTracker.Api.Data.Repositories;
using GoalTracker.Api.Domain;
using GoalTracker.Api.Domain.Entities;
using GoalTracker.Api.Dtos.Goals;
using Microsoft.AspNetCore.Mvc;

namespace GoalTracker.Api.Controllers;

[ApiController]
[Route("api")]
public class GoalsController(MemberRepository memberRepository, GoalRepository goalRepository) : ControllerBase
{
    [HttpPost("members/{memberId:guid}/goals")]
    public async Task<ActionResult<GoalResponse>> CreateGoal(
        Guid memberId, CreateGoalRequest request, CancellationToken cancellationToken)
    {
        _ = await memberRepository.GetByIdAsync(memberId, cancellationToken) ?? throw NotFoundException.For<Member>(memberId);

        var goal = await goalRepository.CreateAsync(memberId, request.GoalDate, request.Title, request.Description, cancellationToken);

        return CreatedAtAction(nameof(GetGoal), new { id = goal.Id }, goal.ToResponse());
    }

    [HttpGet("members/{memberId:guid}/goals")]
    public async Task<ActionResult<IReadOnlyList<GoalResponse>>> GetGoalsForMember(
        Guid memberId, [FromQuery] DateOnly? date, CancellationToken cancellationToken)
    {
        _ = await memberRepository.GetByIdAsync(memberId, cancellationToken) ?? throw NotFoundException.For<Member>(memberId);

        var goals = await goalRepository.GetByMemberAsync(memberId, date, cancellationToken);

        return goals.Select(g => g.ToResponse()).ToList();
    }

    [HttpGet("goals/{id:guid}")]
    public async Task<ActionResult<GoalResponse>> GetGoal(Guid id, CancellationToken cancellationToken)
    {
        var goal = await goalRepository.GetByIdAsync(id, cancellationToken)
            ?? throw NotFoundException.For<Goal>(id);

        return goal.ToResponse();
    }

    [HttpPut("goals/{id:guid}")]
    public async Task<ActionResult<GoalResponse>> UpdateGoal(
        Guid id, UpdateGoalRequest request, CancellationToken cancellationToken)
    {
        var goal = await goalRepository.UpdateAsync(id, request.Title, request.Description, cancellationToken)
            ?? throw NotFoundException.For<Goal>(id);

        return goal.ToResponse();
    }

    [HttpPatch("goals/{id:guid}/status")]
    public async Task<ActionResult<GoalResponse>> UpdateGoalStatus(
        Guid id, UpdateGoalStatusRequest request, CancellationToken cancellationToken)
    {
        var goal = await goalRepository.GetByIdAsync(id, cancellationToken)
            ?? throw NotFoundException.For<Goal>(id);

        if (!GoalStatusTransitions.IsAllowed(goal.Status, request.Status))
        {
            throw new InvalidStatusTransitionException(goal.Status, request.Status);
        }

        var updated = await goalRepository.UpdateStatusAsync(id, goal.Status, request.Status, cancellationToken);

        // The SP only applies the change if the status is still `goal.Status`. If a concurrent
        // request moved it first, the update is a no-op and `updated.Status` is unchanged —
        // reject rather than report a success we didn't perform.
        if (updated.Status != request.Status)
        {
            throw new InvalidStatusTransitionException(updated.Status, request.Status);
        }

        return updated.ToResponse();
    }
}
