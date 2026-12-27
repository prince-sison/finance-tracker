using Finance.Api.Common.Results;
using Finance.Api.Features.Categories.DTOs;
using Finance.Api.Features.Transactions.Enums;
using Finance.Api.Infrastructure.Mediator;

namespace Finance.Api.Features.Categories.GetAll;

public sealed record GetAllCategoriesQuery(TransactionType? TransactionType, bool IncludeInactive) : IRequest<Result<IEnumerable<CategoryDto>>>;