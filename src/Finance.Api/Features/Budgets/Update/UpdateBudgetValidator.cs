using FluentValidation;

namespace Finance.Api.Features.Budgets.Update;

public sealed class UpdateBudgetValidator : AbstractValidator<UpdateBudgetCommand>
{
    public UpdateBudgetValidator()
    {
        RuleFor(x => x.Dto.Amount)
            .GreaterThan(0)
            .PrecisionScale(18, 2, true)
            .OverridePropertyName("amount");
    }
}