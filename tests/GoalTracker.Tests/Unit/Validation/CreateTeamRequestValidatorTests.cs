using FluentAssertions;
using GoalTracker.Api.Dtos.Teams;
using GoalTracker.Api.Validation;

namespace GoalTracker.Tests.Unit.Validation;

public class CreateTeamRequestValidatorTests
{
    private readonly CreateTeamRequestValidator _validator = new();

    [Fact]
    public void Validate_WithValidName_HasNoErrors()
    {
        var result = _validator.Validate(new CreateTeamRequest("Engineering"));

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Validate_WithEmptyName_HasError(string name)
    {
        var result = _validator.Validate(new CreateTeamRequest(name));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_WithNameTooLong_HasError()
    {
        var result = _validator.Validate(new CreateTeamRequest(new string('a', 101)));

        result.IsValid.Should().BeFalse();
    }
}
