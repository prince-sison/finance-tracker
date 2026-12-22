using Finance.Api.Features.Categories.Enums;
using Finance.Api.Features.Transactions.Entity;

namespace Finance.Api.Features.Categories.Entity;

public class Category
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public CategoryType Type { get; set; }
    public bool IsActive { get; set; }
    public string? Color { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<Transaction> Transactions { get; set; } = [];
}