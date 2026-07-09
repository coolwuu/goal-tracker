using FluentAssertions;
using GoalTracker.Api.Domain.Enums;
using GoalTracker.Api.Dtos.Goals;
using GoalTracker.Api.Validation;

namespace GoalTracker.Tests.Unit.Validation;

public class UpdateGoalStatusRequestValidatorTests
{
    private readonly UpdateGoalStatusRequestValidator _validator = new();

    [Fact]
    public void Validate_WithValidStatus_HasNoErrors()
    {
        var result = _validator.Validate(new UpdateGoalStatusRequest(GoalStatus.InProgress));

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithUndefinedStatus_HasError()
    {
        var result = _validator.Validate(new UpdateGoalStatusRequest((GoalStatus)999));

        result.IsValid.Should().BeFalse();
    }
}
