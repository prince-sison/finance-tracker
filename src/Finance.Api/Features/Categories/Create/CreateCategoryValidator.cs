using Finance.Api.Features.Categories.DTOs;
using FluentValidation;

namespace Finance.Api.Features.Categories.Create;

public sealed class CreateCategoryValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryValidator()
    {
        RuleFor(x => x.Dto.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(50).WithMessage("Name cannot exceed 50 characters.")
            .OverridePropertyName("name");
        RuleFor(x => x.Dto.Color)
            .NotEmpty()
            .Matches(@"^#[0-9A-Fa-f]{6}\z")
            .OverridePropertyName("color");
        RuleFor(x => x.Dto.Type)
            .IsInEnum()
            .WithMessage("Type is invalid.")
            .OverridePropertyName("type");
    }
}