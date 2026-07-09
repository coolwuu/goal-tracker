using FluentAssertions;
using GoalTracker.Api.Dtos.Goals;
using GoalTracker.Api.Validation;

namespace GoalTracker.Tests.Unit.Validation;

public class UpdateGoalRequestValidatorTests
{
    private readonly UpdateGoalRequestValidator _validator = new();

    [Fact]
    public void Validate_WithValidRequest_HasNoErrors()
    {
        var result = _validator.Validate(new UpdateGoalRequest("Title", "Description"));

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithEmptyTitle_HasError()
    {
        var result = _validator.Validate(new UpdateGoalRequest(string.Empty, null));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_WithDescriptionTooLong_HasError()
    {
        var result = _validator.Validate(new UpdateGoalRequest("Title", new string('a', 2001)));

        result.IsValid.Should().BeFalse();
    }
}
