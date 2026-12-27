using Finance.Api.Common.Errors;
using Finance.Api.Features.Transactions.DTOs;
using Finance.Api.Features.Transactions.Enums;
using Finance.Api.Features.Transactions.GetById;

namespace Finance.Tests.Features.Transactions.GetById;

public class GetTransactionByIdHandlerTests : SqliteTestBase
{
    [Fact]
    public async Task Existing_transaction_is_returned_with_category_details()
    {
        var category = SeededCategory("Food", TransactionType.Expense);
        var transaction = await AddTransactionAsync(category);
        await AddTransactionAsync(SeededCategory("Bills", TransactionType.Expense));

        using var db = CreateContext();
        var result = await new GetTransactionByIdHandler(db).Handle(new GetTransactionByIdQuery(transaction.Id));

        Assert.True(result.IsSuccess);
        Assert.Equal(
            new TransactionDto(transaction.Id, transaction.Amount, transaction.Type, transaction.Date,
                transaction.Note, category.Id, category.Name, category.Color),
            result.Value);
    }

    [Fact]
    public async Task Missing_transaction_returns_not_found()
    {
        using var db = CreateContext();
        var result = await new GetTransactionByIdHandler(db).Handle(new GetTransactionByIdQuery(Guid.NewGuid()));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        Assert.Equal("Transaction.NotFound", result.Error.Code);
    }
}
