using Finance.Api.Features.Categories.Create;
using Finance.Api.Features.Categories.DTOs;
using Finance.Api.Features.Transactions.Enums;
using FluentValidation.TestHelper;

namespace Finance.Tests.Features.Categories.Create;

public class CreateCategoryValidatorTests
{
    private static CreateCategoryCommand Command(
        string name = "Groceries",
        string color = "#22c55E",
        TransactionType type = TransactionType.Expense) =>
        new(new CreateCategoryDto { Name = name, Color = color, Type = type });

    [Fact]
    public void Valid_command_has_no_errors()
    {
        new CreateCategoryValidator().TestValidate(Command(name: new string('a', 50)))
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Invalid_fields_have_errors()
    {
        var result = new CreateCategoryValidator()
            .TestValidate(Command(name: "   ", color: "", type: (TransactionType)999));

        result.ShouldHaveValidationErrorFor("name");
        result.ShouldHaveValidationErrorFor("color");
        result.ShouldHaveValidationErrorFor("type");
    }

    [Fact]
    public void Name_longer_than_50_characters_has_error()
    {
        new CreateCategoryValidator().TestValidate(Command(name: new string('a', 51)))
            .ShouldHaveValidationErrorFor("name");
    }

    [Theory]
    [InlineData("22C55E")]
    [InlineData("#FFF")]
    [InlineData("#GGGGGG")]
    [InlineData("#22C55E0")]
    [InlineData("#22C55E\n")]
    public void Color_that_is_not_six_digit_hex_has_error(string color)
    {
        new CreateCategoryValidator().TestValidate(Command(color: color))
            .ShouldHaveValidationErrorFor("color");
    }
}
