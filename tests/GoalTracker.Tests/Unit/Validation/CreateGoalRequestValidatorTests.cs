using FluentAssertions;
using GoalTracker.Api.Dtos.Goals;
using GoalTracker.Api.Validation;

namespace GoalTracker.Tests.Unit.Validation;

public class CreateGoalRequestValidatorTests
{
    private readonly CreateGoalRequestValidator _validator = new();

    [Fact]
    public void Validate_WithValidRequest_HasNoErrors()
    {
        var result = _validator.Validate(
            new CreateGoalRequest(DateOnly.FromDateTime(DateTime.UtcNow), "Ship feature", "details"));

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithDefaultDate_HasError()
    {
        var result = _validator.Validate(new CreateGoalRequest(default, "Ship feature", null));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_WithEmptyTitle_HasError()
    {
        var result = _validator.Validate(
            new CreateGoalRequest(DateOnly.FromDateTime(DateTime.UtcNow), string.Empty, null));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_WithDescriptionTooLong_HasError()
    {
        var result = _validator.Validate(
            new CreateGoalRequest(DateOnly.FromDateTime(DateTime.UtcNow), "Title", new string('a', 2001)));

        result.IsValid.Should().BeFalse();
    }
}
