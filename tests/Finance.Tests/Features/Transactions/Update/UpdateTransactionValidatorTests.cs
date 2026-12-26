using Finance.Api.Features.Transactions.DTOs;
using Finance.Api.Features.Transactions.Enums;
using Finance.Api.Features.Transactions.Update;
using FluentValidation.TestHelper;

namespace Finance.Tests.Features.Transactions.Update;

public class UpdateTransactionValidatorTests
{
    [Fact]
    public void Valid_command_has_no_errors()
    {
        var command = new UpdateTransactionCommand(Guid.NewGuid(), new UpdateTransactionDto
        {
            Amount = 10.50m,
            Type = TransactionType.Expense,
            Date = new DateOnly(2026, 1, 15),
            CategoryId = Guid.NewGuid(),
            Note = new string('a', 100)
        });

        new UpdateTransactionValidator().TestValidate(command)
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Invalid_fields_have_errors()
    {
        var command = new UpdateTransactionCommand(Guid.Empty, new UpdateTransactionDto
        {
            Amount = 0,
            Type = (TransactionType)999,
            Date = default,
            CategoryId = Guid.Empty,
            Note = new string('a', 101)
        });

        var result = new UpdateTransactionValidator().TestValidate(command);

        result.ShouldHaveValidationErrorFor("id");
        result.ShouldHaveValidationErrorFor("amount");
        result.ShouldHaveValidationErrorFor("type");
        result.ShouldHaveValidationErrorFor("date");
        result.ShouldHaveValidationErrorFor("categoryId");
        result.ShouldHaveValidationErrorFor("note");
    }

    [Fact]
    public void Amount_with_more_than_two_decimals_has_error()
    {
        var command = new UpdateTransactionCommand(Guid.NewGuid(), new UpdateTransactionDto
        {
            Amount = 10.005m,
            Type = TransactionType.Expense,
            Date = new DateOnly(2026, 1, 15),
            CategoryId = Guid.NewGuid()
        });

        new UpdateTransactionValidator().TestValidate(command)
            .ShouldHaveValidationErrorFor("amount");
    }
}
