using Finance.Api.Common.Errors;
using Finance.Api.Features.Budgets.DTOs;
using Finance.Api.Features.Budgets.Entity;
using Finance.Api.Features.Budgets.Update;
using Finance.Api.Features.Transactions.Enums;
using Microsoft.EntityFrameworkCore;

namespace Finance.Tests.Features.Budgets.Update;

public class UpdateBudgetHandlerTests : SqliteTestBase
{
    private static readonly DateTime SeededAt = new(2026, 1, 15, 8, 0, 0, DateTimeKind.Utc);

    private static UpdateBudgetCommand Command(Guid id) =>
        new(id, new UpdateBudgetDto { Amount = 7500.75m });

    private async Task<Budget> AddBudgetAsync()
    {
        var budget = new Budget
        {
            Id = Guid.NewGuid(),
            Amount = 5000.50m,
            Month = new DateOnly(2026, 2, 1),
            CategoryId = SeededCategory("Food", TransactionType.Expense).Id,
            CreatedAt = SeededAt,
            UpdatedAt = SeededAt
        };

        using var db = CreateContext();
        db.Budgets.Add(budget);
        await db.SaveChangesAsync();

        return budget;
    }

    [Fact]
    public async Task Valid_command_updates_amount_and_timestamp_only()
    {
        var budget = await AddBudgetAsync();

        using var db = CreateContext();
        var result = await new UpdateBudgetHandler(db).Handle(Command(budget.Id));

        Assert.True(result.IsSuccess);
        Assert.Equal(budget.Id, result.Value);

        using var assertDb = CreateContext();
        var saved = await assertDb.Budgets.SingleAsync();
        Assert.Equal(7500.75m, saved.Amount);
        Assert.True(saved.UpdatedAt > SeededAt);
        Assert.Equal(SeededAt, saved.CreatedAt);
        Assert.Equal(budget.Month, saved.Month);
        Assert.Equal(budget.CategoryId, saved.CategoryId);
    }

    [Fact]
    public async Task Missing_budget_returns_not_found()
    {
        var budget = await AddBudgetAsync();

        using var db = CreateContext();
        var result = await new UpdateBudgetHandler(db).Handle(Command(Guid.NewGuid()));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        Assert.Equal("Budget.NotFound", result.Error.Code);

        using var assertDb = CreateContext();
        Assert.Equal(budget.Amount, (await assertDb.Budgets.SingleAsync()).Amount);
    }
}
