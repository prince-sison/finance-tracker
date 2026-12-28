using Finance.Api.Common.Errors;
using Finance.Api.Common.Results;
using Finance.Api.Infrastructure.Mediator;
using Finance.Api.Infrastructure.Persistence;

namespace Finance.Api.Features.Budgets.Update;

public sealed class UpdateBudgetHandler(FinanceDbContext db) : IRequestHandler<UpdateBudgetCommand, Result<Guid>>
{
    private readonly FinanceDbContext _db = db;

    public async Task<Result<Guid>> Handle(UpdateBudgetCommand request, CancellationToken cancellationToken = default)
    {
        var budget = await _db.Budgets.FindAsync([request.Id], cancellationToken);

        if (budget is null)
            return Result.Failure<Guid>(Error.NotFound("Budget.NotFound", "Budget was not found"));

        budget.Amount = request.Dto.Amount;
        budget.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);

        return Result.Success(budget.Id);
    }
}