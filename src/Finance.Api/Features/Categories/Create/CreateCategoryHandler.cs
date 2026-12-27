using Finance.Api.Common.Errors;
using Finance.Api.Common.Results;
using Finance.Api.Features.Categories.DTOs;
using Finance.Api.Features.Categories.Entity;
using Finance.Api.Infrastructure.Mediator;
using Finance.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Features.Categories.Create;

public sealed class CreateCategoryHandler(FinanceDbContext financeDbContext) : IRequestHandler<CreateCategoryCommand, Result<CategoryDto>>
{
    private readonly FinanceDbContext _financeDbContext = financeDbContext;

    public async Task<Result<CategoryDto>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        var name = dto.Name.Trim();

        var category = await _financeDbContext.Categories.FirstOrDefaultAsync(c => c.Name == name && c.Type == dto.Type, cancellationToken);

        if (category is { IsActive: true })
            return Result.Failure<CategoryDto>(Error.Conflict("Category.AlreadyExists", "Category already exists."));

        if (category is null)
        {
            category = new Category
            {
                Id = Guid.NewGuid(),
                Name = name,
                Type = dto.Type,
                Color = dto.Color,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _financeDbContext.Categories.Add(category);
        }

        category.IsActive = true;
        category.Color = dto.Color;

        await _financeDbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(new CategoryDto(
            category.Id,
            category.Name,
            category.Type,
            category.Color,
            category.IsActive
        ));
    }
}