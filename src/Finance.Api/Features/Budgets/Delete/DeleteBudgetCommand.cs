using Finance.Api.Common.Results;
using Finance.Api.Infrastructure.Mediator;

namespace Finance.Api.Features.Budgets.Delete;

public sealed record DeleteBudgetCommand(Guid Id) : IRequest<Result>;