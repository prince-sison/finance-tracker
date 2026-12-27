using Finance.Api.Common.Results;
using Finance.Api.Infrastructure.Mediator;

namespace Finance.Api.Features.Categories.Delete;

public sealed record DeleteCategoryCommand(Guid Id) : IRequest<Result>;