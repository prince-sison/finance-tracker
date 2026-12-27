using Finance.Api.Features.Transactions.Enums;

namespace Finance.Api.Features.Categories.DTOs;

public sealed class CreateCategoryDto
{
    public required string Name { get; set; }
    public required TransactionType Type { get; set; }
    public required string Color { get; set; }
}