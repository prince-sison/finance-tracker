using Finance.Api.Common.Results;
using Finance.Api.Features.Budgets.DTOs;
using Finance.Api.Infrastructure.Mediator;
using Finance.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Features.Budgets.GetByMonth;

public sealed class GetBudgetsByMonthHandler(FinanceDbContext db) : IRequestHandler<GetBudgetsByMonthQuery, Result<IList<BudgetDto>>>
{
    private readonly FinanceDbContext _db = db;

    public async Task<Result<IList<BudgetDto>>> Handle(GetBudgetsByMonthQuery request, CancellationToken cancellationToken = default)
    {
        var month = new DateOnly(request.Month.Year, request.Month.Month, 1);

        var budgets = await _db.Budgets
            .Where(b => b.Month == month)
            .OrderBy(b => b.Category.Name)
            .Select(b => new BudgetDto
            (
                b.Id,
                b.Amount,
                b.Month,
                b.CategoryId,
                b.Category.Name,
                b.Category.Color
            )).ToListAsync(cancellationToken);

        return Result.Success<IList<BudgetDto>>(budgets);
    }
}