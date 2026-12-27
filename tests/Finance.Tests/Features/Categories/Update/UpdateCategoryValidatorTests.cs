using Finance.Api.Features.Categories.DTOs;
using Finance.Api.Features.Categories.Update;
using FluentValidation.TestHelper;

namespace Finance.Tests.Features.Categories.Update;

public class UpdateCategoryValidatorTests
{
    private static UpdateCategoryCommand Command(Guid id, string name, string color) =>
        new(id, new UpdateCategoryDto { Name = name, Color = color, IsActive = true });

    [Fact]
    public void Valid_command_has_no_errors()
    {
        new UpdateCategoryValidator()
            .TestValidate(Command(Guid.NewGuid(), new string('a', 50), "#22C55E"))
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Invalid_fields_have_errors()
    {
        var result = new UpdateCategoryValidator()
            .TestValidate(Command(Guid.Empty, new string('a', 51), "red"));

        result.ShouldHaveValidationErrorFor("id");
        result.ShouldHaveValidationErrorFor("name");
        result.ShouldHaveValidationErrorFor("color");
    }
}
