using Finance.Api.Common.Errors;
using Finance.Api.Common.Results;
using Finance.Api.Features.Transactions.Entity;
using Finance.Api.Infrastructure.Mediator;
using Finance.Api.Infrastructure.Persistence;

namespace Finance.Api.Features.Transactions.Create;

public sealed class CreateTransactionHandler(FinanceDbContext financeDbContext) : IRequestHandler<CreateTransactionCommand, Result<Guid>>
{
    private readonly FinanceDbContext _financeDbContext = financeDbContext;

    public async Task<Result<Guid>> Handle(CreateTransactionCommand request, CancellationToken cancellationToken = default)
    {
        var dto = request.Dto;

        var category = await _financeDbContext.Categories.FindAsync([dto.CategoryId], cancellationToken);

        if (category is null || !category.IsActive)
        {
            return Result.Failure<Guid>(Error.NotFound("Category.NotFound", "Category was not found."));
        }

        if (category.Type != dto.Type)
        {
            return Result.Failure<Guid>(Error.Validation("Category.TypeMismatch", "Category type does not match the transaction type."));
        }

        var now = DateTime.UtcNow;

        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            Amount = dto.Amount,
            Type = dto.Type,
            Date = dto.Date,
            Note = dto.Note,
            CategoryId = dto.CategoryId,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _financeDbContext.Transactions.AddAsync(transaction, cancellationToken);
        await _financeDbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(transaction.Id);
    }
}