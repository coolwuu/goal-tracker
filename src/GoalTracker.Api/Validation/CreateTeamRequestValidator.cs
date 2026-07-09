using FluentValidation;
using GoalTracker.Api.Dtos.Teams;

namespace GoalTracker.Api.Validation;

public class CreateTeamRequestValidator : AbstractValidator<CreateTeamRequest>
{
    public CreateTeamRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
    }
}
