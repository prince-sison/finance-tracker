using Finance.Api.Common.Results;
using Finance.Api.Infrastructure.Mediator;

namespace Finance.Api.Features.Transactions.Delete;

public sealed record DeleteTransactionCommand(Guid TransactionId) : IRequest<Result>;