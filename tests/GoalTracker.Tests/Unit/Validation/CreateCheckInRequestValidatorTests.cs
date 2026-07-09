using FluentAssertions;
using GoalTracker.Api.Dtos.CheckIns;
using GoalTracker.Api.Validation;

namespace GoalTracker.Tests.Unit.Validation;

public class CreateCheckInRequestValidatorTests
{
    private readonly CreateCheckInRequestValidator _validator = new();

    [Fact]
    public void Validate_WithValidRequest_HasNoErrors()
    {
        var result = _validator.Validate(new CreateCheckInRequest("On track", 50));

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void Validate_WithProgressOutOfRange_HasError(int progress)
    {
        var result = _validator.Validate(new CreateCheckInRequest("Note", progress));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_WithEmptyNote_HasError()
    {
        var result = _validator.Validate(new CreateCheckInRequest(string.Empty, 50));

        result.IsValid.Should().BeFalse();
    }
}
