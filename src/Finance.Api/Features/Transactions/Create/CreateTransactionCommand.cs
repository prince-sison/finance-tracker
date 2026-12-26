using Finance.Api.Common.Results;
using Finance.Api.Features.Transactions.DTOs;
using Finance.Api.Infrastructure.Mediator;

namespace Finance.Api.Features.Transactions.Create;

public sealed record CreateTransactionCommand(CreateTransactionDto Dto) : IRequest<Result<Guid>>;