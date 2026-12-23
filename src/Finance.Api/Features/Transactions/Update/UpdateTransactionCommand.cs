using Finance.Api.Common.Results;
using Finance.Api.Features.Transactions.DTOs;
using Finance.Api.Infrastructure.Mediator;

namespace Finance.Api.Features.Transactions.Update;

public sealed record UpdateTransactionCommand(Guid Id, UpdateTransactionDto Dto) : IRequest<Result<TransactionDto>>;