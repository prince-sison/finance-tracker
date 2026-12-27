using FluentValidation;

namespace Finance.Api.Features.Categories.Update;

public sealed class UpdateCategoryValidator : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .OverridePropertyName("id");

        RuleFor(x => x.Dto.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(50).WithMessage("Name cannot exceed 50 characters.")
            .OverridePropertyName("name");

        RuleFor(x => x.Dto.Color)
            .NotEmpty()
            .Matches(@"^#[0-9A-Fa-f]{6}\z")
            .OverridePropertyName("color");
    }
}