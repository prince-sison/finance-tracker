using Finance.Api.Common.Errors;
using Finance.Api.Features.Categories.DTOs;
using Finance.Api.Features.Categories.Update;
using Finance.Api.Features.Transactions.Enums;
using Microsoft.EntityFrameworkCore;

namespace Finance.Tests.Features.Categories.Update;

public class UpdateCategoryHandlerTests : SqliteTestBase
{
    private static UpdateCategoryCommand Command(Guid id, string name, bool isActive = true) =>
        new(id, new UpdateCategoryDto { Name = name, Color = "#A855F7", IsActive = isActive });

    [Fact]
    public async Task Valid_command_updates_category_and_keeps_type()
    {
        var category = SeededCategory("Food", TransactionType.Expense);

        using var db = CreateContext();
        var result = await new UpdateCategoryHandler(db)
            .Handle(Command(category.Id, "  Dining  ", isActive: false));

        Assert.True(result.IsSuccess);
        Assert.Equal(category.Id, result.Value);

        using var assertDb = CreateContext();
        var saved = await assertDb.Categories.SingleAsync(c => c.Id == category.Id);
        Assert.Equal("Dining", saved.Name);
        Assert.Equal("#A855F7", saved.Color);
        Assert.False(saved.IsActive);
        Assert.Equal(TransactionType.Expense, saved.Type);
    }

    [Fact]
    public async Task Missing_category_returns_not_found()
    {
        using var db = CreateContext();
        var result = await new UpdateCategoryHandler(db).Handle(Command(Guid.NewGuid(), "Dining"));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        Assert.Equal("Category.NotFound", result.Error.Code);
    }

    [Theory]
    [InlineData("Bills")]
    [InlineData("  Bills  ")]
    public async Task Name_used_by_another_category_of_same_type_returns_conflict(string name)
    {
        var category = SeededCategory("Food", TransactionType.Expense);

        using var db = CreateContext();
        var result = await new UpdateCategoryHandler(db).Handle(Command(category.Id, name));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.Error.Type);
        Assert.Equal("Category.AlreadyExists", result.Error.Code);

        using var assertDb = CreateContext();
        Assert.Equal("Food", (await assertDb.Categories.SingleAsync(c => c.Id == category.Id)).Name);
    }

    [Theory]
    [InlineData("Food")] // its own name
    [InlineData("Salary")] // used by an income category only
    public async Task Name_not_used_by_another_category_of_same_type_is_allowed(string name)
    {
        var category = SeededCategory("Food", TransactionType.Expense);

        using var db = CreateContext();
        var result = await new UpdateCategoryHandler(db).Handle(Command(category.Id, name));

        Assert.True(result.IsSuccess);
    }
}
