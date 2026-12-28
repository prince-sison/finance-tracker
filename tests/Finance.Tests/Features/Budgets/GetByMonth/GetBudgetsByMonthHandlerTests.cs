using Finance.Api.Features.Budgets.DTOs;
using Finance.Api.Features.Budgets.Entity;
using Finance.Api.Features.Budgets.GetByMonth;
using Finance.Api.Features.Categories.Entity;
using Finance.Api.Features.Transactions.Enums;

namespace Finance.Tests.Features.Budgets.GetByMonth;

public class GetBudgetsByMonthHandlerTests : SqliteTestBase
{
    [Theory]
    [InlineData(1)]
    [InlineData(15)]
    [InlineData(28)]
    public async Task Returns_budgets_of_the_requested_month_ordered_by_category_name(int day)
    {
        var food = SeededCategory("Food", TransactionType.Expense);
        var bills = SeededCategory("Bills", TransactionType.Expense);

        var foodBudget = await AddBudgetAsync(food, new DateOnly(2026, 2, 1), 5000.50m);
        var billsBudget = await AddBudgetAsync(bills, new DateOnly(2026, 2, 1), 1200.25m);
        await AddBudgetAsync(food, new DateOnly(2026, 1, 1), 100m);
        await AddBudgetAsync(food, new DateOnly(2026, 3, 1), 200m);
        await AddBudgetAsync(food, new DateOnly(2025, 2, 1), 300m);

        using var db = CreateContext();
        var result = await new GetBudgetsByMonthHandler(db)
            .Handle(new GetBudgetsByMonthQuery(new DateOnly(2026, 2, day)));

        Assert.True(result.IsSuccess);
        Assert.Equal(
            [
                new BudgetDto(billsBudget.Id, 1200.25m, new DateOnly(2026, 2, 1), bills.Id, bills.Name, bills.Color),
                new BudgetDto(foodBudget.Id, 5000.50m, new DateOnly(2026, 2, 1), food.Id, food.Name, food.Color)
            ],
            result.Value);
    }

    [Fact]
    public async Task Month_without_budgets_returns_empty_list()
    {
        await AddBudgetAsync(SeededCategory("Food", TransactionType.Expense), new DateOnly(2026, 1, 1), 100m);

        using var db = CreateContext();
        var result = await new GetBudgetsByMonthHandler(db)
            .Handle(new GetBudgetsByMonthQuery(new DateOnly(2026, 2, 1)));

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value);
    }

    private async Task<Budget> AddBudgetAsync(Category category, DateOnly month, decimal amount)
    {
        var timestamp = new DateTime(2026, 1, 15, 8, 0, 0, DateTimeKind.Utc);
        var budget = new Budget
        {
            Id = Guid.NewGuid(),
            CategoryId = category.Id,
            Month = month,
            Amount = amount,
            CreatedAt = timestamp,
            UpdatedAt = timestamp
        };

        using var db = CreateContext();
        db.Budgets.Add(budget);
        await db.SaveChangesAsync();

        return budget;
    }
}
