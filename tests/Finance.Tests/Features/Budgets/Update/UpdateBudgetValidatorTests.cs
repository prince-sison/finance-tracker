using Finance.Api.Features.Budgets.DTOs;
using Finance.Api.Features.Budgets.Update;
using FluentValidation.TestHelper;

namespace Finance.Tests.Features.Budgets.Update;

public class UpdateBudgetValidatorTests
{
    private static UpdateBudgetCommand Command(decimal amount) =>
        new(Guid.NewGuid(), new UpdateBudgetDto { Amount = amount });

    public static TheoryData<decimal> InvalidAmounts => new()
    {
        0m,
        -1m,
        10.005m, // more than two decimals
        10_000_000_000_000_000m // exceeds numeric(18,2)
    };

    [Fact]
    public void Valid_command_has_no_errors()
    {
        new UpdateBudgetValidator().TestValidate(Command(7500.75m))
            .ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [MemberData(nameof(InvalidAmounts))]
    public void Invalid_amount_has_error(decimal amount)
    {
        new UpdateBudgetValidator().TestValidate(Command(amount))
            .ShouldHaveValidationErrorFor("amount");
    }
}
