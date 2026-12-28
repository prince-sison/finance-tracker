using Finance.Api.Common.Errors;
using Finance.Api.Features.Budgets.Create;
using Finance.Api.Features.Budgets.DTOs;
using Finance.Api.Features.Transactions.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Npgsql;

namespace Finance.Tests.Features.Budgets.Create;

public class CreateBudgetHandlerTests : SqliteTestBase
{
    private static CreateBudgetCommand Command(Guid categoryId, DateOnly? month = null) =>
        new(new CreateBudgetDto
        {
            CategoryId = categoryId,
            Amount = 5000.50m,
            Month = month ?? new DateOnly(2026, 2, 1)
        });

    [Fact]
    public async Task Valid_command_saves_budget()
    {
        var category = SeededCategory("Food", TransactionType.Expense);

        using var db = CreateContext();
        var result = await new CreateBudgetHandler(db).Handle(Command(category.Id));

        Assert.True(result.IsSuccess);

        using var assertDb = CreateContext();
        var saved = await assertDb.Budgets.SingleAsync();
        Assert.Equal(result.Value, saved.Id);
        Assert.Equal(5000.50m, saved.Amount);
        Assert.Equal(new DateOnly(2026, 2, 1), saved.Month);
        Assert.Equal(category.Id, saved.CategoryId);
        Assert.NotEqual(default, saved.CreatedAt);
        Assert.Equal(saved.CreatedAt, saved.UpdatedAt);
    }

    [Fact]
    public async Task Missing_category_returns_not_found()
    {
        using var db = CreateContext();
        var result = await new CreateBudgetHandler(db).Handle(Command(Guid.NewGuid()));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        Assert.Equal("Category.NotFound", result.Error.Code);

        using var assertDb = CreateContext();
        Assert.False(await assertDb.Budgets.AnyAsync());
    }

    [Fact]
    public async Task Inactive_category_returns_not_found()
    {
        var category = SeededCategory("Food", TransactionType.Expense);
        await DeactivateCategoryAsync(category.Id);

        using var db = CreateContext();
        var result = await new CreateBudgetHandler(db).Handle(Command(category.Id));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        Assert.Equal("Category.NotFound", result.Error.Code);

        using var assertDb = CreateContext();
        Assert.False(await assertDb.Budgets.AnyAsync());
    }

    [Fact]
    public async Task Income_category_returns_validation_error()
    {
        var category = SeededCategory("Salary", TransactionType.Income);

        using var db = CreateContext();
        var result = await new CreateBudgetHandler(db).Handle(Command(category.Id));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
        Assert.Equal("Category.NotExpense", result.Error.Code);

        using var assertDb = CreateContext();
        Assert.False(await assertDb.Budgets.AnyAsync());
    }

    [Fact]
    public async Task Duplicate_category_and_month_returns_conflict()
    {
        var category = SeededCategory("Food", TransactionType.Expense);

        using var firstDb = CreateContext();
        await new CreateBudgetHandler(firstDb).Handle(Command(category.Id));

        using var db = CreateContext();
        var result = await new CreateBudgetHandler(db).Handle(Command(category.Id));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.Error.Type);
        Assert.Equal("Budget.AlreadyExists", result.Error.Code);

        using var assertDb = CreateContext();
        Assert.Equal(1, await assertDb.Budgets.CountAsync());
    }

    [Fact]
    public async Task Concurrent_duplicate_on_save_returns_conflict()
    {
        var category = SeededCategory("Food", TransactionType.Expense);

        using var db = CreateContext(new UniqueViolationInterceptor("IX_Budgets_CategoryId_Month"));
        var result = await new CreateBudgetHandler(db).Handle(Command(category.Id));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.Error.Type);
        Assert.Equal("Budget.AlreadyExists", result.Error.Code);
    }

    [Fact]
    public async Task Other_unique_violation_on_save_is_not_swallowed()
    {
        var category = SeededCategory("Food", TransactionType.Expense);

        using var db = CreateContext(new UniqueViolationInterceptor("PK_Budgets"));

        await Assert.ThrowsAsync<DbUpdateException>(
            () => new CreateBudgetHandler(db).Handle(Command(category.Id)));
    }

    // SQLite cannot raise a PostgresException, so the failed insert is simulated.
    private sealed class UniqueViolationInterceptor(string constraintName) : SaveChangesInterceptor
    {
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default) =>
            throw new DbUpdateException("Insert failed.", new PostgresException(
                "duplicate key value violates unique constraint",
                "ERROR",
                "ERROR",
                PostgresErrorCodes.UniqueViolation,
                constraintName: constraintName));
    }

    [Fact]
    public async Task Same_category_in_another_month_saves_budget()
    {
        var category = SeededCategory("Food", TransactionType.Expense);

        using var firstDb = CreateContext();
        await new CreateBudgetHandler(firstDb).Handle(Command(category.Id));

        using var db = CreateContext();
        var result = await new CreateBudgetHandler(db).Handle(Command(category.Id, new DateOnly(2026, 3, 1)));

        Assert.True(result.IsSuccess);

        using var assertDb = CreateContext();
        Assert.Equal(2, await assertDb.Budgets.CountAsync());
    }
}
