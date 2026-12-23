using Finance.Api.Common.Results;
using Finance.Api.Features.Transactions.DTOs;
using Finance.Api.Infrastructure.Mediator;

namespace Finance.Api.Features.Transactions.GetAll;

public sealed record GetAllTransactionsQuery() : IRequest<Result<List<TransactionDto>>>;