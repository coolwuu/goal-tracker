using FluentAssertions;
using GoalTracker.Api.Data.Repositories;
using GoalTracker.Api.Domain.Enums;
using Microsoft.Extensions.DependencyInjection;

namespace GoalTracker.Tests.Api;

/// <summary>
/// Exercises the optimistic-concurrency guard in
/// [dbo].[GoalTracker_Goal_UpdateStatus_2026.07.09] directly against
/// <see cref="GoalRepository"/> (bypassing the controller's own transition
/// check) to prove the SP itself rejects a stale @ExpectedFrom rather than
/// relying solely on the C# validation to prevent a lost-update race.
/// </summary>
[Collection(DatabaseCollection.Name)]
public class GoalRepositoryConcurrencyTests(CustomWebApplicationFactory factory)
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task UpdateStatusAsync_WithStaleExpectedFrom_DoesNotApplyChange()
    {
        var team = await TestDataFactory.CreateTeamAsync(_client);
        var member = await TestDataFactory.CreateMemberAsync(_client, team.Id);
        var goal = await TestDataFactory.CreateGoalAsync(_client, member.Id);

        using var scope = factory.Services.CreateScope();
        var goalRepository = scope.ServiceProvider.GetRequiredService<GoalRepository>();

        var afterFirstUpdate = await goalRepository.UpdateStatusAsync(
            goal.Id, expectedFrom: GoalStatus.Planned, status: GoalStatus.InProgress, CancellationToken.None);

        afterFirstUpdate.Status.Should().Be(GoalStatus.InProgress);

        // Stale: current status is now InProgress, but this call still asserts Planned -
        // simulating a second request that read the goal before the first update landed.
        var afterStaleUpdate = await goalRepository.UpdateStatusAsync(
            goal.Id, expectedFrom: GoalStatus.Planned, status: GoalStatus.Done, CancellationToken.None);

        afterStaleUpdate.Status.Should().Be(GoalStatus.InProgress);
    }
}
