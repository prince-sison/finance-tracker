using Finance.Api.Common.Results;
using Finance.Api.Features.Budgets.DTOs;
using Finance.Api.Infrastructure.Mediator;

namespace Finance.Api.Features.Budgets.Create;

public sealed record CreateBudgetCommand(CreateBudgetDto Dto) : IRequest<Result<Guid>>;