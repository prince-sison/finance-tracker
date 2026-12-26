using FluentValidation;

namespace Finance.Api.Features.Transactions.Update;

public sealed class UpdateTransactionValidator : AbstractValidator<UpdateTransactionCommand>
{
    public UpdateTransactionValidator()
    {
        RuleFor(x => x.Id).NotEmpty().OverridePropertyName("id");
        RuleFor(x => x.Dto.Amount).GreaterThan(0).PrecisionScale(18, 2, true).OverridePropertyName("amount");
        RuleFor(x => x.Dto.Type).IsInEnum().OverridePropertyName("type");
        RuleFor(x => x.Dto.Date).NotEmpty().OverridePropertyName("date");
        RuleFor(x => x.Dto.CategoryId).NotEmpty().OverridePropertyName("categoryId");
        RuleFor(x => x.Dto.Note).MaximumLength(100).OverridePropertyName("note");
    }
}