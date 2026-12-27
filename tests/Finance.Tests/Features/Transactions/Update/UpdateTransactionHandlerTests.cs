using Finance.Api.Common.Errors;
using Finance.Api.Features.Transactions.DTOs;
using Finance.Api.Features.Transactions.Enums;
using Finance.Api.Features.Transactions.Update;
using Microsoft.EntityFrameworkCore;

namespace Finance.Tests.Features.Transactions.Update;

public class UpdateTransactionHandlerTests : SqliteTestBase
{
    private static UpdateTransactionCommand Command(
        Guid id,
        Guid categoryId,
        TransactionType type = TransactionType.Expense) =>
        new(id, new UpdateTransactionDto
        {
            Amount = 250.75m,
            Type = type,
            Date = new DateOnly(2026, 3, 1),
            CategoryId = categoryId,
            Note = "Updated"
        });

    [Fact]
    public async Task Valid_command_updates_transaction()
    {
        var original = await AddTransactionAsync(SeededCategory("Food", TransactionType.Expense));
        var category = SeededCategory("Salary", TransactionType.Income);

        using var db = CreateContext();
        var result = await new UpdateTransactionHandler(db)
            .Handle(Command(original.Id, category.Id, TransactionType.Income));

        Assert.True(result.IsSuccess);
        Assert.Equal(
            new TransactionDto(original.Id, 250.75m, TransactionType.Income, new DateOnly(2026, 3, 1),
                "Updated", category.Id, category.Name, category.Color),
            result.Value);

        using var assertDb = CreateContext();
        var saved = await assertDb.Transactions.SingleAsync();
        Assert.Equal(250.75m, saved.Amount);
        Assert.Equal(TransactionType.Income, saved.Type);
        Assert.Equal(new DateOnly(2026, 3, 1), saved.Date);
        Assert.Equal(category.Id, saved.CategoryId);
        Assert.Equal("Updated", saved.Note);
        Assert.Equal(original.CreatedAt, saved.CreatedAt);
        Assert.True(saved.UpdatedAt > original.UpdatedAt);
    }

    [Fact]
    public async Task Missing_transaction_returns_not_found()
    {
        var category = SeededCategory("Food", TransactionType.Expense);

        using var db = CreateContext();
        var result = await new UpdateTransactionHandler(db).Handle(Command(Guid.NewGuid(), category.Id));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        Assert.Equal("Transaction.NotFound", result.Error.Code);
    }

    [Fact]
    public async Task Missing_category_returns_not_found()
    {
        var original = await AddTransactionAsync(SeededCategory("Food", TransactionType.Expense));

        using var db = CreateContext();
        var result = await new UpdateTransactionHandler(db).Handle(Command(original.Id, Guid.NewGuid()));

        Assert.True(result.IsFailure);
        Assert.Equal("Category.NotFound", result.Error.Code);

        using var assertDb = CreateContext();
        Assert.Equal(original.Amount, (await assertDb.Transactions.SingleAsync()).Amount);
    }

    [Fact]
    public async Task Changing_to_inactive_category_returns_not_found()
    {
        var original = await AddTransactionAsync(SeededCategory("Food", TransactionType.Expense));
        var inactive = SeededCategory("Bills", TransactionType.Expense);
        await DeactivateCategoryAsync(inactive.Id);

        using var db = CreateContext();
        var result = await new UpdateTransactionHandler(db).Handle(Command(original.Id, inactive.Id));

        Assert.True(result.IsFailure);
        Assert.Equal("Category.NotFound", result.Error.Code);

        using var assertDb = CreateContext();
        Assert.Equal(original.CategoryId, (await assertDb.Transactions.SingleAsync()).CategoryId);
    }

    [Fact]
    public async Task Keeping_current_inactive_category_is_allowed()
    {
        var category = SeededCategory("Food", TransactionType.Expense);
        var original = await AddTransactionAsync(category);
        await DeactivateCategoryAsync(category.Id);

        using var db = CreateContext();
        var result = await new UpdateTransactionHandler(db).Handle(Command(original.Id, category.Id));

        Assert.True(result.IsSuccess);
        Assert.Equal(250.75m, result.Value.Amount);
    }

    [Fact]
    public async Task Category_of_other_type_returns_validation_error()
    {
        var original = await AddTransactionAsync(SeededCategory("Food", TransactionType.Expense));
        var income = SeededCategory("Salary", TransactionType.Income);

        using var db = CreateContext();
        var result = await new UpdateTransactionHandler(db)
            .Handle(Command(original.Id, income.Id, TransactionType.Expense));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
        Assert.Equal("Category.TypeMismatch", result.Error.Code);

        using var assertDb = CreateContext();
        Assert.Equal(original.CategoryId, (await assertDb.Transactions.SingleAsync()).CategoryId);
    }
}
