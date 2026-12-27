using Finance.Api.Common.Errors;
using Finance.Api.Common.Results;
using Finance.Api.Features.Categories.DTOs;
using Finance.Api.Infrastructure.Mediator;
using Finance.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Features.Categories.GetById;

public sealed class GetCategoryByIdHandler(FinanceDbContext financeDbContext) : IRequestHandler<GetCategoryByIdQuery, Result<CategoryDto>>
{
    private readonly FinanceDbContext _financeDbContext = financeDbContext;

    public async Task<Result<CategoryDto>> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken = default)
    {
        var query = _financeDbContext.Categories.AsQueryable();

        var category = await query
            .Where(c => c.Id == request.Id)
            .Select(c => new CategoryDto(c.Id, c.Name, c.Type, c.Color, c.IsActive))
            .FirstOrDefaultAsync(cancellationToken);

        if (category is null)
        {
            return Result.Failure<CategoryDto>(Error.NotFound("Category.NotFound", "Category was not found"));
        }

        return Result.Success(category);
    }
}