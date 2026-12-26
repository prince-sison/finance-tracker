using Finance.Api.Common.Errors;
using Finance.Api.Features.Transactions.Delete;
using Finance.Api.Features.Transactions.Entity;
using Finance.Api.Features.Transactions.Enums;
using Finance.Api.Infrastructure.Persistence;
using Finance.Api.Infrastructure.Seeds;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Finance.Tests.Features.Transactions.Delete;

public class DeleteTransactionHandlerTests : IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public DeleteTransactionHandlerTests()
    {
        _connection.Open(); // buhay ang in-memory DB habang bukas ang connection

        using var db = CreateContext();
        db.Database.EnsureCreated(); // gagawa ng tables at seed categories
    }

    public void Dispose() => _connection.Dispose();

    private FinanceDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<FinanceDbContext>().UseSqlite(_connection).Options);

    private async Task<Guid> AddTransactionAsync()
    {
        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            Amount = 100.50m,
            Type = TransactionType.Expense,
            Date = new DateOnly(2026, 1, 15),
            CategoryId = CategorySeed.Data.First(c => c.Type == TransactionType.Expense).Id
        };

        using var db = CreateContext();
        db.Transactions.Add(transaction);
        await db.SaveChangesAsync();

        return transaction.Id;
    }

    [Fact]
    public async Task Existing_transaction_is_deleted()
    {
        // Arrange
        var id = await AddTransactionAsync();

        // Act
        using var db = CreateContext();
        var result = await new DeleteTransactionHandler(db).Handle(new DeleteTransactionCommand(id));

        // Assert
        Assert.True(result.IsSuccess);

        using var assertDb = CreateContext();
        Assert.False(await assertDb.Transactions.AnyAsync(t => t.Id == id));
    }

    [Fact]
    public async Task Missing_transaction_returns_not_found()
    {
        var id = Guid.NewGuid();

        using var db = CreateContext();
        var result = await new DeleteTransactionHandler(db).Handle(new DeleteTransactionCommand(id));

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        Assert.Equal("Transaction.NotFound", result.Error.Code);
    }

    [Fact]
    public async Task Other_transactions_are_not_deleted()
    {
        // Arrange
        var idToDelete = await AddTransactionAsync();
        var idToKeep = await AddTransactionAsync();

        // Act
        using var db = CreateContext();
        var result = await new DeleteTransactionHandler(db).Handle(new DeleteTransactionCommand(idToDelete));

        // Assert
        Assert.True(result.IsSuccess);

        using var assertDb = CreateContext();
        Assert.False(await assertDb.Transactions.AnyAsync(t => t.Id == idToDelete));
        Assert.True(await assertDb.Transactions.AnyAsync(t => t.Id == idToKeep));
    }
}