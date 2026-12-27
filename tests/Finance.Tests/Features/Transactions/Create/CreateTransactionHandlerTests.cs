using Finance.Api.Common.Errors;
using Finance.Api.Features.Transactions.Create;
using Finance.Api.Features.Transactions.DTOs;
using Finance.Api.Features.Transactions.Enums;
using Microsoft.EntityFrameworkCore;

namespace Finance.Tests.Features.Transactions.Create;

public class CreateTransactionHandlerTests : SqliteTestBase
{
    private static CreateTransactionCommand Command(Guid categoryId, TransactionType type = TransactionType.Expense) =>
        new(new CreateTransactionDto
        {
            Amount = 1234.56m,
            Type = type,
            Date = new DateOnly(2026, 2, 20),
            CategoryId = categoryId,
            Note = "Groceries"
        });

    [Fact]
    public async Task Valid_command_saves_transaction()
    {
        var category = SeededCategory("Food", TransactionType.Expense);

        using var db = CreateContext();
        var result = await new CreateTransactionHandler(db).Handle(Command(category.Id));

        Assert.True(result.IsSuccess);

        using var assertDb = CreateContext();
        var saved = await assertDb.Transactions.SingleAsync();
        Assert.Equal(result.Value, saved.Id);
        Assert.Equal(1234.56m, saved.Amount);
        Assert.Equal(TransactionType.Expense, saved.Type);
        Assert.Equal(new DateOnly(2026, 2, 20), saved.Date);
        Assert.Equal(category.Id, saved.CategoryId);
        Assert.Equal("Groceries", saved.Note);
        Assert.NotEqual(default, saved.CreatedAt);
        Assert.Equal(saved.CreatedAt, saved.UpdatedAt);
    }

    [Fact]
    public async Task Missing_category_returns_not_found()
    {
        using var db = CreateContext();
        var result = await new CreateTransactionHandler(db).Handle(Command(Guid.NewGuid()));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        Assert.Equal("Category.NotFound", result.Error.Code);

        using var assertDb = CreateContext();
        Assert.False(await assertDb.Transactions.AnyAsync());
    }

    [Fact]
    public async Task Inactive_category_returns_not_found()
    {
        var category = SeededCategory("Food", TransactionType.Expense);
        await DeactivateCategoryAsync(category.Id);

        using var db = CreateContext();
        var result = await new CreateTransactionHandler(db).Handle(Command(category.Id));

        Assert.True(result.IsFailure);
        Assert.Equal("Category.NotFound", result.Error.Code);

        using var assertDb = CreateContext();
        Assert.False(await assertDb.Transactions.AnyAsync());
    }

    [Fact]
    public async Task Category_of_other_type_returns_validation_error()
    {
        var category = SeededCategory("Salary", TransactionType.Income);

        using var db = CreateContext();
        var result = await new CreateTransactionHandler(db).Handle(Command(category.Id, TransactionType.Expense));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
        Assert.Equal("Category.TypeMismatch", result.Error.Code);

        using var assertDb = CreateContext();
        Assert.False(await assertDb.Transactions.AnyAsync());
    }
}
