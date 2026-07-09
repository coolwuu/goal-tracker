using FluentValidation;
using GoalTracker.Api.Dtos.Goals;

namespace GoalTracker.Api.Validation;

public class CreateGoalRequestValidator : AbstractValidator<CreateGoalRequest>
{
    public CreateGoalRequestValidator()
    {
        RuleFor(x => x.GoalDate).NotEqual(default(DateOnly));
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(2000);
    }
}
