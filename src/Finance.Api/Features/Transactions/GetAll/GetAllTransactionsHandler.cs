using Finance.Api.Common.Results;
using Finance.Api.Features.Transactions.DTOs;
using Finance.Api.Infrastructure.Mediator;
using Finance.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Features.Transactions.GetAll;

public sealed class GetAllTransactionsHandler(FinanceDbContext financeDbContext) : IRequestHandler<GetAllTransactionsQuery, Result<List<TransactionDto>>>
{
    private readonly FinanceDbContext _financeDbContext = financeDbContext;

    public async Task<Result<List<TransactionDto>>> Handle(GetAllTransactionsQuery request, CancellationToken cancellationToken = default)
    {
        var transactions = await _financeDbContext.Transactions
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.CreatedAt)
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
            .ToListAsync(cancellationToken);

        return Result.Success(transactions);
    }
}