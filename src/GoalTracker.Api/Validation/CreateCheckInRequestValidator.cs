using FluentValidation;
using GoalTracker.Api.Dtos.CheckIns;

namespace GoalTracker.Api.Validation;

public class CreateCheckInRequestValidator : AbstractValidator<CreateCheckInRequest>
{
    public CreateCheckInRequestValidator()
    {
        RuleFor(x => x.Note).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.ProgressPercent).InclusiveBetween(0, 100);
    }
}
