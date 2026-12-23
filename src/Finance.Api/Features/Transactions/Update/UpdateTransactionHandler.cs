using Finance.Api.Common.Errors;
using Finance.Api.Common.Results;
using Finance.Api.Features.Transactions.DTOs;
using Finance.Api.Infrastructure.Mediator;
using Finance.Api.Infrastructure.Persistence;

namespace Finance.Api.Features.Transactions.Update;

public sealed class UpdateTransactionHandler(FinanceDbContext financeDbContext) : IRequestHandler<UpdateTransactionCommand, Result<TransactionDto>>
{
    private readonly FinanceDbContext _financeDbContext = financeDbContext;

    public async Task<Result<TransactionDto>> Handle(UpdateTransactionCommand request, CancellationToken cancellationToken = default)
    {
        var dto = request.Dto;

        var transaction = await _financeDbContext.Transactions.FindAsync([request.Id], cancellationToken);

        if (transaction is null)
            return Result.Failure<TransactionDto>(Error.NotFound("Transaction.NotFound", "Transaction not found"));

        var category = await _financeDbContext.Categories.FindAsync([dto.CategoryId], cancellationToken);

        if (category is null || (!category.IsActive && transaction.CategoryId != dto.CategoryId))
            return Result.Failure<TransactionDto>(Error.NotFound("Category.NotFound", "Category was not found."));

        if (category.Type != dto.Type)
            return Result.Failure<TransactionDto>(Error.Validation("Category.TypeMismatch", "Category type does not match transaction type."));

        transaction.Amount = dto.Amount;
        transaction.Type = dto.Type;
        transaction.Date = dto.Date;
        transaction.CategoryId = dto.CategoryId;
        transaction.Note = dto.Note;
        transaction.UpdatedAt = DateTime.UtcNow;

        await _financeDbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(new TransactionDto(
            transaction.Id,
            transaction.Amount,
            transaction.Type,
            transaction.Date,
            transaction.Note,
            transaction.CategoryId,
            category.Name,
            category.Color
        ));
    }
}