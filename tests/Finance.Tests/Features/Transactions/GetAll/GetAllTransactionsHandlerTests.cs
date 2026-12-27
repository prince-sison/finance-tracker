using Finance.Api.Features.Transactions.Enums;
using Finance.Api.Features.Transactions.GetAll;

namespace Finance.Tests.Features.Transactions.GetAll;

public class GetAllTransactionsHandlerTests : SqliteTestBase
{
    [Fact]
    public async Task No_transactions_returns_empty_list()
    {
        using var db = CreateContext();
        var result = await new GetAllTransactionsHandler(db).Handle(new GetAllTransactionsQuery());

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value);
    }

    [Fact]
    public async Task Transactions_are_ordered_by_newest_date_then_newest_created()
    {
        var category = SeededCategory("Food", TransactionType.Expense);
        var day = new DateOnly(2026, 1, 15);
        var createdAt = new DateTime(2026, 1, 20, 8, 0, 0, DateTimeKind.Utc);

        var older = await AddTransactionAsync(category, day.AddDays(-1), createdAt.AddHours(2));
        var sameDayFirst = await AddTransactionAsync(category, day, createdAt);
        var sameDaySecond = await AddTransactionAsync(category, day, createdAt.AddHours(1));
        var newest = await AddTransactionAsync(category, day.AddDays(1), createdAt.AddHours(-1));

        using var db = CreateContext();
        var result = await new GetAllTransactionsHandler(db).Handle(new GetAllTransactionsQuery());

        Assert.Equal(
            [newest.Id, sameDaySecond.Id, sameDayFirst.Id, older.Id],
            result.Value.Select(t => t.Id));
        Assert.All(result.Value, t =>
        {
            Assert.Equal(category.Name, t.CategoryName);
            Assert.Equal(category.Color, t.CategoryColor);
        });
    }
}
