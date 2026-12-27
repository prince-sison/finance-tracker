using Finance.Api.Common.Errors;
using Finance.Api.Features.Categories.Delete;
using Finance.Api.Features.Transactions.Enums;
using Finance.Api.Infrastructure.Seeds;
using Microsoft.EntityFrameworkCore;

namespace Finance.Tests.Features.Categories.Delete;

public class DeleteCategoryHandlerTests : SqliteTestBase
{
    [Fact]
    public async Task Category_is_deactivated_and_its_transactions_are_kept()
    {
        var category = SeededCategory("Food", TransactionType.Expense);
        var transaction = await AddTransactionAsync(category);

        using var db = CreateContext();
        var result = await new DeleteCategoryHandler(db).Handle(new DeleteCategoryCommand(category.Id));

        Assert.True(result.IsSuccess);

        using var assertDb = CreateContext();
        Assert.False((await assertDb.Categories.SingleAsync(c => c.Id == category.Id)).IsActive);
        Assert.Equal(category.Id, (await assertDb.Transactions.SingleAsync(t => t.Id == transaction.Id)).CategoryId);
        Assert.Equal(CategorySeed.Data.Length - 1, await assertDb.Categories.CountAsync(c => c.IsActive));
    }

    [Fact]
    public async Task Missing_category_returns_not_found()
    {
        using var db = CreateContext();
        var result = await new DeleteCategoryHandler(db).Handle(new DeleteCategoryCommand(Guid.NewGuid()));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        Assert.Equal("Category.NotFound", result.Error.Code);
    }
}
