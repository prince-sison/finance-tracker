using Finance.Api.Features.Transactions.Create;
using Finance.Api.Features.Transactions.DTOs;
using Finance.Api.Features.Transactions.Enums;
using FluentValidation.TestHelper;

namespace Finance.Tests.Features.Transactions.Create;

public class CreateTransactionValidatorTests
{
    [Theory]
    [InlineData(0.01)]
    [InlineData(10.50)]
    public void Valid_amount_has_no_error(decimal amount)
    {
        var command = new CreateTransactionCommand(new CreateTransactionDto
        {
            Amount = amount,
            Type = TransactionType.Expense,
            Date = new DateOnly(2026, 1, 15),
            CategoryId = Guid.NewGuid()
        });

        new CreateTransactionValidator().TestValidate(command)
            .ShouldNotHaveValidationErrorFor("amount");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(10.005)]
    public void Invalid_amount_has_error(decimal amount)
    {
        var command = new CreateTransactionCommand(new CreateTransactionDto
        {
            Amount = amount,
            Type = TransactionType.Expense,
            Date = new DateOnly(2026, 1, 15),
            CategoryId = Guid.NewGuid()
        });

        new CreateTransactionValidator().TestValidate(command)
            .ShouldHaveValidationErrorFor("amount");
    }
}