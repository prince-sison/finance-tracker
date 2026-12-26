using Finance.Api.Common.Results;
using Finance.Api.Features.Transactions.DTOs;
using Finance.Api.Infrastructure.Mediator;

namespace Finance.Api.Features.Transactions.GetById;

public sealed record GetTransactionByIdQuery(Guid Id) : IRequest<Result<TransactionDto>>;