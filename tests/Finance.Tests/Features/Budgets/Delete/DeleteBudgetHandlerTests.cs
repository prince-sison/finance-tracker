using Finance.Api.Common.Errors;
using Finance.Api.Features.Budgets.Delete;
using Finance.Api.Features.Budgets.Entity;
using Finance.Api.Features.Transactions.Enums;
using Microsoft.EntityFrameworkCore;

namespace Finance.Tests.Features.Budgets.Delete;

public class DeleteBudgetHandlerTests : SqliteTestBase
{
    private async Task<Guid> AddBudgetAsync(DateOnly month)
    {
        var budget = new Budget
        {
            Id = Guid.NewGuid(),
            Amount = 5000.50m,
            Month = month,
            CategoryId = SeededCategory("Food", TransactionType.Expense).Id
        };

        using var db = CreateContext();
        db.Budgets.Add(budget);
        await db.SaveChangesAsync();

        return budget.Id;
    }

    [Fact]
    public async Task Existing_budget_is_deleted_and_others_are_kept()
    {
        var idToDelete = await AddBudgetAsync(new DateOnly(2026, 2, 1));
        var idToKeep = await AddBudgetAsync(new DateOnly(2026, 3, 1));

        using var db = CreateContext();
        var result = await new DeleteBudgetHandler(db).Handle(new DeleteBudgetCommand(idToDelete));

        Assert.True(result.IsSuccess);

        using var assertDb = CreateContext();
        Assert.Equal(idToKeep, (await assertDb.Budgets.SingleAsync()).Id);
    }

    [Fact]
    public async Task Missing_budget_returns_not_found()
    {
        var id = await AddBudgetAsync(new DateOnly(2026, 2, 1));

        using var db = CreateContext();
        var result = await new DeleteBudgetHandler(db).Handle(new DeleteBudgetCommand(Guid.NewGuid()));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        Assert.Equal("Budget.NotFound", result.Error.Code);

        using var assertDb = CreateContext();
        Assert.Equal(id, (await assertDb.Budgets.SingleAsync()).Id);
    }
}
