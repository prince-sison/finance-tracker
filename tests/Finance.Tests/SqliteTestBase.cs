using Finance.Api.Features.Categories.Entity;
using Finance.Api.Features.Transactions.Entity;
using Finance.Api.Features.Transactions.Enums;
using Finance.Api.Infrastructure.Persistence;
using Finance.Api.Infrastructure.Seeds;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Finance.Tests;

public abstract class SqliteTestBase : IDisposable
{
    // The in-memory database lives only while this connection is open.
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    protected SqliteTestBase()
    {
        _connection.Open();

        using var db = CreateContext();
        db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        _connection.Dispose();
        GC.SuppressFinalize(this);
    }

    protected FinanceDbContext CreateContext(params IInterceptor[] interceptors) =>
        new(new DbContextOptionsBuilder<FinanceDbContext>()
            .UseSqlite(_connection)
            .AddInterceptors(interceptors)
            .Options);

    protected static Category SeededCategory(string name, TransactionType type) =>
        CategorySeed.Data.Single(c => c.Name == name && c.Type == type);

    protected async Task<Transaction> AddTransactionAsync(
        Category category,
        DateOnly? date = null,
        DateTime? createdAt = null)
    {
        var timestamp = createdAt ?? new DateTime(2026, 1, 15, 8, 0, 0, DateTimeKind.Utc);
        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            Amount = 100.50m,
            Type = category.Type,
            Date = date ?? new DateOnly(2026, 1, 15),
            Note = "Original",
            CategoryId = category.Id,
            CreatedAt = timestamp,
            UpdatedAt = timestamp
        };

        using var db = CreateContext();
        db.Transactions.Add(transaction);
        await db.SaveChangesAsync();

        return transaction;
    }

    protected async Task DeactivateCategoryAsync(Guid id)
    {
        using var db = CreateContext();
        var category = await db.Categories.SingleAsync(c => c.Id == id);
        category.IsActive = false;
        await db.SaveChangesAsync();
    }
}
