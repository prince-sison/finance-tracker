using Finance.Api.Features.Transactions.Create;
using Finance.Api.Features.Transactions.DTOs;
using Finance.Api.Features.Transactions.Enums;
using FluentValidation.TestHelper;

namespace Finance.Tests.Features.Transactions.Create;

public class CreateTransactionValidatorTests
{
    [Fact]
    public void Valid_command_has_no_errors()
    {
        var command = new CreateTransactionCommand(new CreateTransactionDto
        {
            Amount = 10.50m,
            Type = TransactionType.Expense,
            Date = new DateOnly(2026, 1, 15),
            CategoryId = Guid.NewGuid(),
            Note = new string('a', 100)
        });

        new CreateTransactionValidator().TestValidate(command)
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Invalid_fields_have_errors()
    {
        var command = new CreateTransactionCommand(new CreateTransactionDto
        {
            Amount = 0,
            Type = (TransactionType)999,
            Date = default,
            CategoryId = Guid.Empty,
            Note = new string('a', 101)
        });

        var result = new CreateTransactionValidator().TestValidate(command);

        result.ShouldHaveValidationErrorFor("amount");
        result.ShouldHaveValidationErrorFor("type");
        result.ShouldHaveValidationErrorFor("date");
        result.ShouldHaveValidationErrorFor("categoryId");
        result.ShouldHaveValidationErrorFor("note");
    }

    [Fact]
    public void Amount_with_more_than_two_decimals_has_error()
    {
        var command = new CreateTransactionCommand(new CreateTransactionDto
        {
            Amount = 10.005m,
            Type = TransactionType.Expense,
            Date = new DateOnly(2026, 1, 15),
            CategoryId = Guid.NewGuid()
        });

        new CreateTransactionValidator().TestValidate(command)
            .ShouldHaveValidationErrorFor("amount");
    }
}