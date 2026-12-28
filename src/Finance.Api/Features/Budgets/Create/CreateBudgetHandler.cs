using Finance.Api.Common.Errors;
using Finance.Api.Common.Results;
using Finance.Api.Infrastructure.Mediator;
using Finance.Api.Infrastructure.Persistence;
using Finance.Api.Features.Budgets.Entity;
using Microsoft.EntityFrameworkCore;
using Finance.Api.Features.Transactions.Enums;

namespace Finance.Api.Features.Budgets.Create;

public sealed class CreateBudgetHandler(FinanceDbContext db) : IRequestHandler<CreateBudgetCommand, Result<Guid>>
{
    private readonly FinanceDbContext _db = db;

    public async Task<Result<Guid>> Handle(CreateBudgetCommand request, CancellationToken cancellationToken = default)
    {
        var category = await _db.Categories.FindAsync([request.Dto.CategoryId], cancellationToken);

        if (category is null || !category.IsActive)
            return Result.Failure<Guid>(Error.NotFound("Category.NotFound", "The category was not found."));

        if (category.Type != TransactionType.Expense)
            return Result.Failure<Guid>(Error.Validation("Category.NotExpense", "Budgets can only be set for expense categories."));

        var budgetExists = await _db.Budgets
            .AnyAsync(b => b.CategoryId == request.Dto.CategoryId && b.Month == request.Dto.Month, cancellationToken);

        if (budgetExists)
            return Result.Failure<Guid>(Error.Conflict("Budget.AlreadyExists", "A budget for this category and month already exists."));

        var now = DateTime.UtcNow;

        var budget = new Budget
        {
            CategoryId = request.Dto.CategoryId,
            Month = request.Dto.Month,
            Amount = request.Dto.Amount,
            CreatedAt = now,
            UpdatedAt = now
        };

        _db.Budgets.Add(budget);
        await _db.SaveChangesAsync(cancellationToken);

        return Result.Success(budget.Id);
    }
}