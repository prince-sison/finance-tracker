using Finance.Api.Common.Results;
using Finance.Api.Features.Categories.DTOs;
using Finance.Api.Infrastructure.Mediator;

namespace Finance.Api.Features.Categories.GetById;

public sealed record GetCategoryByIdQuery(Guid Id) : IRequest<Result<CategoryDto>>;