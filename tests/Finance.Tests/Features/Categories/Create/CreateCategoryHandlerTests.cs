using Finance.Api.Common.Errors;
using Finance.Api.Features.Categories.Create;
using Finance.Api.Features.Categories.DTOs;
using Finance.Api.Features.Transactions.Enums;
using Finance.Api.Infrastructure.Seeds;
using Microsoft.EntityFrameworkCore;

namespace Finance.Tests.Features.Categories.Create;

public class CreateCategoryHandlerTests : SqliteTestBase
{
    private static CreateCategoryCommand Command(string name, TransactionType type = TransactionType.Expense) =>
        new(new CreateCategoryDto { Name = name, Type = type, Color = "#A855F7" });

    [Fact]
    public async Task New_category_is_saved_as_active_with_trimmed_name()
    {
        using var db = CreateContext();
        var result = await new CreateCategoryHandler(db).Handle(Command("  Health  "), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(
            new CategoryDto(result.Value.Id, "Health", TransactionType.Expense, "#A855F7", true),
            result.Value);

        using var assertDb = CreateContext();
        var saved = await assertDb.Categories.SingleAsync(c => c.Id == result.Value.Id);
        Assert.Equal("Health", saved.Name);
        Assert.True(saved.IsActive);
        Assert.NotEqual(default, saved.CreatedAt);
    }

    [Theory]
    [InlineData("Food")]
    [InlineData("  Food  ")]
    public async Task Existing_active_category_returns_conflict(string name)
    {
        var existing = SeededCategory("Food", TransactionType.Expense);

        using var db = CreateContext();
        var result = await new CreateCategoryHandler(db).Handle(Command(name), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.Error.Type);
        Assert.Equal("Category.AlreadyExists", result.Error.Code);

        using var assertDb = CreateContext();
        Assert.Equal(CategorySeed.Data.Length, await assertDb.Categories.CountAsync());
        Assert.Equal(existing.Color, (await assertDb.Categories.SingleAsync(c => c.Id == existing.Id)).Color);
    }

    [Fact]
    public async Task Same_name_with_other_type_is_allowed()
    {
        using var db = CreateContext();
        var result = await new CreateCategoryHandler(db)
            .Handle(Command("Food", TransactionType.Income), CancellationToken.None);

        Assert.True(result.IsSuccess);

        using var assertDb = CreateContext();
        Assert.Equal(2, await assertDb.Categories.CountAsync(c => c.Name == "Food"));
    }

    [Theory]
    [InlineData("Food")]
    [InlineData("  Food  ")]
    public async Task Inactive_category_is_reactivated_with_new_color(string name)
    {
        var existing = SeededCategory("Food", TransactionType.Expense);
        await DeactivateCategoryAsync(existing.Id);

        using var db = CreateContext();
        var result = await new CreateCategoryHandler(db).Handle(Command(name), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(existing.Id, result.Value.Id);

        using var assertDb = CreateContext();
        var saved = await assertDb.Categories.SingleAsync(c => c.Id == existing.Id);
        Assert.True(saved.IsActive);
        Assert.Equal("#A855F7", saved.Color);
        Assert.Equal(CategorySeed.Data.Length, await assertDb.Categories.CountAsync());
    }
}
