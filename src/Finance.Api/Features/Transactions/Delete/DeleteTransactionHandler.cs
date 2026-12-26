using Finance.Api.Common.Errors;
using Finance.Api.Common.Results;
using Finance.Api.Infrastructure.Mediator;
using Finance.Api.Infrastructure.Persistence;

namespace Finance.Api.Features.Transactions.Delete;

public sealed class DeleteTransactionHandler(FinanceDbContext financeDbContext) : IRequestHandler<DeleteTransactionCommand, Result>
{
    private readonly FinanceDbContext _financeDbContext = financeDbContext;

    public async Task<Result> Handle(DeleteTransactionCommand request, CancellationToken cancellationToken = default)
    {
        var transaction = await _financeDbContext.Transactions.FindAsync([request.TransactionId], cancellationToken);

        if (transaction is null)
            return Result.Failure(Error.NotFound("Transaction.NotFound", "Transaction not found"));

        _financeDbContext.Transactions.Remove(transaction);
        await _financeDbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}