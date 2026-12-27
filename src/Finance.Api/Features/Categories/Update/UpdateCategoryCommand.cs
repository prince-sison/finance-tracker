using Finance.Api.Common.Results;
using Finance.Api.Features.Categories.DTOs;
using Finance.Api.Infrastructure.Mediator;

namespace Finance.Api.Features.Categories.Update;

public sealed record UpdateCategoryCommand(Guid Id, UpdateCategoryDto Dto) : IRequest<Result<Guid>>;