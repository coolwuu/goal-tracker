using FluentValidation;
using GoalTracker.Api.Dtos.Goals;

namespace GoalTracker.Api.Validation;

public class UpdateGoalStatusRequestValidator : AbstractValidator<UpdateGoalStatusRequest>
{
    public UpdateGoalStatusRequestValidator()
    {
        RuleFor(x => x.Status).IsInEnum();
    }
}
