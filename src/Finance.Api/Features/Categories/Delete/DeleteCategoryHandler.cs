using Finance.Api.Common.Errors;
using Finance.Api.Common.Results;
using Finance.Api.Features.Categories.Entity;
using Finance.Api.Infrastructure.Mediator;
using Finance.Api.Infrastructure.Persistence;

namespace Finance.Api.Features.Categories.Delete;

public sealed class DeleteCategoryHandler(FinanceDbContext financeDbContext) : IRequestHandler<DeleteCategoryCommand, Result>
{
    private readonly FinanceDbContext _financeDbContext = financeDbContext;

    public async Task<Result> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken = default)
    {
        var category = await _financeDbContext.Categories.FindAsync([request.Id], cancellationToken);

        if (category is null)
            return Result.Failure(Error.NotFound("Category.NotFound", "Category was not found."));

        category.IsActive = false;
        await _financeDbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}