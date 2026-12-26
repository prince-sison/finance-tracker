using Finance.Api.Common.Errors;
using Finance.Api.Common.Results;
using Finance.Api.Features.Transactions.DTOs;
using Finance.Api.Infrastructure.Mediator;
using Finance.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Features.Transactions.GetById;

public sealed class GetTransactionByIdHandler(FinanceDbContext financeDbContext) : IRequestHandler<GetTransactionByIdQuery, Result<TransactionDto>>
{
    private readonly FinanceDbContext _financeDbContext = financeDbContext;

    public async Task<Result<TransactionDto>> Handle(GetTransactionByIdQuery request, CancellationToken cancellationToken = default)
    {
        var transaction = await _financeDbContext.Transactions
            .Where(t => t.Id == request.Id)
            .Select(t => new TransactionDto(
                t.Id,
                t.Amount,
                t.Type,
                t.Date,
                t.Note,
                t.CategoryId,
                t.Category.Name,
                t.Category.Color
            ))
            .FirstOrDefaultAsync(cancellationToken);

        if (transaction is null)
        {
            return Result.Failure<TransactionDto>(
                Error.NotFound("Transaction.NotFound", "Transaction not found")
            );
        }

        return Result.Success(transaction);
    }
}