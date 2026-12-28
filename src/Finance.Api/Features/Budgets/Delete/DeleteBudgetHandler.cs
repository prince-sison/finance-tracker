using Finance.Api.Common.Errors;
using Finance.Api.Common.Results;
using Finance.Api.Infrastructure.Mediator;
using Finance.Api.Infrastructure.Persistence;

namespace Finance.Api.Features.Budgets.Delete;

public sealed class DeleteBudgetHandler(FinanceDbContext db) : IRequestHandler<DeleteBudgetCommand, Result>
{
    private readonly FinanceDbContext _db = db;

    public async Task<Result> Handle(DeleteBudgetCommand request, CancellationToken cancellationToken = default)
    {
        var budget = await _db.Budgets.FindAsync([request.Id], cancellationToken);

        if (budget is null)
            return Result.Failure(Error.NotFound("Budget.NotFound", "Budget was not found"));

        _db.Budgets.Remove(budget);
        await _db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}