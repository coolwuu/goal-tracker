using FluentAssertions;
using GoalTracker.Api.Dtos.Members;
using GoalTracker.Api.Validation;

namespace GoalTracker.Tests.Unit.Validation;

public class CreateMemberRequestValidatorTests
{
    private readonly CreateMemberRequestValidator _validator = new();

    [Fact]
    public void Validate_WithValidRequest_HasNoErrors()
    {
        var result = _validator.Validate(new CreateMemberRequest("Alice", "alice@example.com"));

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithInvalidEmail_HasError()
    {
        var result = _validator.Validate(new CreateMemberRequest("Alice", "not-an-email"));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_WithEmptyDisplayName_HasError()
    {
        var result = _validator.Validate(new CreateMemberRequest(string.Empty, "alice@example.com"));

        result.IsValid.Should().BeFalse();
    }
}
