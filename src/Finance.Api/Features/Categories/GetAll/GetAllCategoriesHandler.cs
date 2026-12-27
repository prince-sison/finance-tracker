using Finance.Api.Common.Results;
using Finance.Api.Features.Categories.DTOs;
using Finance.Api.Infrastructure.Mediator;
using Finance.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Features.Categories.GetAll;

public sealed class GetAllCategoriesHandler(FinanceDbContext financeDbContext) : IRequestHandler<GetAllCategoriesQuery, Result<IEnumerable<CategoryDto>>>
{
    private readonly FinanceDbContext _financeDbContext = financeDbContext;

    public async Task<Result<IEnumerable<CategoryDto>>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken = default)
    {
        var query = _financeDbContext.Categories.AsQueryable();

        if (request.TransactionType is not null)
        {
            query = query.Where(c => c.Type == request.TransactionType);
        }

        if (!request.IncludeInactive)
            query = query.Where(c => c.IsActive);

        var categories = await query
            .OrderBy(c => c.Name)
            .Select(c => new CategoryDto(c.Id, c.Name, c.Type, c.Color, c.IsActive))
            .ToListAsync(cancellationToken);

        return Result.Success<IEnumerable<CategoryDto>>(categories);
    }
}