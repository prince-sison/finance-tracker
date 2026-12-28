using Finance.Api.Common.Results;
using Finance.Api.Features.Budgets.DTOs;
using Finance.Api.Infrastructure.Mediator;

namespace Finance.Api.Features.Budgets.Update;

public sealed record UpdateBudgetCommand(Guid Id, UpdateBudgetDto Dto) : IRequest<Result<Guid>>;