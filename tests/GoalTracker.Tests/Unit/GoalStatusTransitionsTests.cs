using FluentAssertions;
using GoalTracker.Api.Domain;
using GoalTracker.Api.Domain.Enums;

namespace GoalTracker.Tests.Unit;

public class GoalStatusTransitionsTests
{
    [Theory]
    [InlineData(GoalStatus.Planned, GoalStatus.InProgress, true)]
    [InlineData(GoalStatus.Planned, GoalStatus.Done, true)]
    [InlineData(GoalStatus.Planned, GoalStatus.Missed, true)]
    [InlineData(GoalStatus.InProgress, GoalStatus.Done, true)]
    [InlineData(GoalStatus.InProgress, GoalStatus.Missed, true)]
    [InlineData(GoalStatus.InProgress, GoalStatus.Planned, false)]
    [InlineData(GoalStatus.Done, GoalStatus.InProgress, false)]
    [InlineData(GoalStatus.Done, GoalStatus.Planned, false)]
    [InlineData(GoalStatus.Done, GoalStatus.Missed, false)]
    [InlineData(GoalStatus.Missed, GoalStatus.Planned, false)]
    [InlineData(GoalStatus.Missed, GoalStatus.Done, false)]
    [InlineData(GoalStatus.Planned, GoalStatus.Planned, false)]
    public void IsAllowed_ReturnsExpectedResult(GoalStatus from, GoalStatus to, bool expected)
    {
        GoalStatusTransitions.IsAllowed(from, to).Should().Be(expected);
    }
}
