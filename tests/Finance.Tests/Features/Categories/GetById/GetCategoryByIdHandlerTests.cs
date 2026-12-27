using Finance.Api.Common.Errors;
using Finance.Api.Features.Categories.DTOs;
using Finance.Api.Features.Categories.GetById;
using Finance.Api.Features.Transactions.Enums;

namespace Finance.Tests.Features.Categories.GetById;

public class GetCategoryByIdHandlerTests : SqliteTestBase
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Existing_category_is_returned_whether_active_or_not(bool isActive)
    {
        var category = SeededCategory("Food", TransactionType.Expense);
        if (!isActive)
            await DeactivateCategoryAsync(category.Id);

        using var db = CreateContext();
        var result = await new GetCategoryByIdHandler(db).Handle(new GetCategoryByIdQuery(category.Id));

        Assert.True(result.IsSuccess);
        Assert.Equal(
            new CategoryDto(category.Id, category.Name, category.Type, category.Color, isActive),
            result.Value);
    }

    [Fact]
    public async Task Missing_category_returns_not_found()
    {
        using var db = CreateContext();
        var result = await new GetCategoryByIdHandler(db).Handle(new GetCategoryByIdQuery(Guid.NewGuid()));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        Assert.Equal("Category.NotFound", result.Error.Code);
    }
}
