using Finance.Api.Common.Errors;
using Finance.Api.Common.Results;
using Finance.Api.Infrastructure.Mediator;
using Finance.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Features.Categories.Update;

public sealed class UpdateCategoryHandler(FinanceDbContext financeDbContext) : IRequestHandler<UpdateCategoryCommand, Result<Guid>>
{
    private readonly FinanceDbContext _financeDbContext = financeDbContext;

    public async Task<Result<Guid>> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken = default)
    {
        var dto = request.Dto;

        var category = await _financeDbContext.Categories.FindAsync([request.Id], cancellationToken);

        if (category is null)
            return Result.Failure<Guid>(Error.NotFound("Category.NotFound", "Category was not found."));

        var name = dto.Name.Trim();

        var exists = await _financeDbContext.Categories.AnyAsync(c => c.Id != category.Id && c.Name == name && c.Type == category.Type, cancellationToken);

        if (exists)
            return Result.Failure<Guid>(Error.Conflict("Category.AlreadyExists", "Category already exists."));

        category.Name = name;
        category.Color = dto.Color;
        category.IsActive = dto.IsActive;

        await _financeDbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(category.Id);
    }
}