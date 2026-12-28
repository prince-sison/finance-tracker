using Finance.Api.Common.Results;
using Finance.Api.Features.Budgets.DTOs;
using Finance.Api.Infrastructure.Mediator;

namespace Finance.Api.Features.Budgets.GetByMonth;

public sealed record GetBudgetsByMonthQuery(DateOnly Month) : IRequest<Result<IList<BudgetDto>>>;