using Finance.Api.Features.Transactions.Entity;
using Finance.Api.Features.Transactions.Enums;

namespace Finance.Api.Features.Categories.Entity;

public class Category
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public TransactionType Type { get; set; }
    public required string Color { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<Transaction> Transactions { get; set; } = [];
}