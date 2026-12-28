using FluentValidation;

namespace Finance.Api.Features.Budgets.Create;

public sealed class CreateBudgetValidator : AbstractValidator<CreateBudgetCommand>
{
    public CreateBudgetValidator()
    {
        RuleFor(x => x.Dto.Amount)
            .GreaterThan(0)
            .PrecisionScale(18, 2, true)
            .OverridePropertyName("amount");

        RuleFor(x => x.Dto.Month)
            .NotEmpty()
            .Must(month => month.Day == 1)
            .WithMessage("Month must be the first day of the month.")
            .OverridePropertyName("month");

        RuleFor(x => x.Dto.CategoryId)
            .NotEmpty()
            .OverridePropertyName("categoryId");
    }
}