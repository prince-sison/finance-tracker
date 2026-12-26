using Finance.Api.Features.Transactions.Enums;
using Finance.Api.Features.Categories.Entity;

namespace Finance.Api.Features.Transactions.Entity;

public class Transaction
{
    public Guid Id { get; set; }
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; }
    public DateOnly Date { get; set; }
    public string? Note { get; set; }
    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}