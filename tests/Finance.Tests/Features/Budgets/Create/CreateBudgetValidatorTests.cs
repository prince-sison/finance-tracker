using Finance.Api.Features.Budgets.Create;
using Finance.Api.Features.Budgets.DTOs;
using FluentValidation.TestHelper;

namespace Finance.Tests.Features.Budgets.Create;

public class CreateBudgetValidatorTests
{
    private static CreateBudgetCommand Command(decimal amount = 5000.50m, DateOnly? month = null) =>
        new(new CreateBudgetDto
        {
            CategoryId = Guid.NewGuid(),
            Amount = amount,
            Month = month ?? new DateOnly(2026, 2, 1)
        });

    [Fact]
    public void Valid_command_has_no_errors()
    {
        new CreateBudgetValidator().TestValidate(Command())
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Invalid_fields_have_errors()
    {
        var command = new CreateBudgetCommand(new CreateBudgetDto
        {
            CategoryId = Guid.Empty,
            Amount = 0,
            Month = default
        });

        var result = new CreateBudgetValidator().TestValidate(command);

        result.ShouldHaveValidationErrorFor("amount");
        result.ShouldHaveValidationErrorFor("month");
        result.ShouldHaveValidationErrorFor("categoryId");
    }

    [Fact]
    public void Month_that_is_not_the_first_day_has_error()
    {
        new CreateBudgetValidator().TestValidate(Command(month: new DateOnly(2026, 2, 2)))
            .ShouldHaveValidationErrorFor("month")
            .WithErrorMessage("Month must be the first day of the month.");
    }

    [Fact]
    public void Amount_with_more_than_two_decimals_has_error()
    {
        new CreateBudgetValidator().TestValidate(Command(amount: 10.005m))
            .ShouldHaveValidationErrorFor("amount");
    }
}
