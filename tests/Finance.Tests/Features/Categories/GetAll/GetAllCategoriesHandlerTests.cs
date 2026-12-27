using Finance.Api.Features.Categories.GetAll;
using Finance.Api.Features.Transactions.Enums;

namespace Finance.Tests.Features.Categories.GetAll;

public class GetAllCategoriesHandlerTests : SqliteTestBase
{
    [Theory]
    [InlineData(false, new[] { "Food", "Other", "Transportation" })]
    [InlineData(true, new[] { "Bills", "Food", "Other", "Transportation" })]
    public async Task Categories_of_requested_type_are_ordered_by_name(bool includeInactive, string[] expected)
    {
        await DeactivateCategoryAsync(SeededCategory("Bills", TransactionType.Expense).Id);

        using var db = CreateContext();
        var result = await new GetAllCategoriesHandler(db)
            .Handle(new GetAllCategoriesQuery(TransactionType.Expense, includeInactive));

        Assert.True(result.IsSuccess);
        Assert.Equal(expected, result.Value.Select(c => c.Name));
        Assert.All(result.Value, c => Assert.Equal(TransactionType.Expense, c.Type));
    }

    [Fact]
    public async Task No_type_filter_returns_both_types()
    {
        using var db = CreateContext();
        var result = await new GetAllCategoriesHandler(db).Handle(new GetAllCategoriesQuery(null, false));

        Assert.Equal(
            ["Bills", "Food", "Other", "Other", "Salary", "Transportation"],
            result.Value.Select(c => c.Name));
    }
}
