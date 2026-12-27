using Finance.Api.Features.Categories.Entity;

namespace Finance.Api.Features.Budgets.Entity;

public class Budget
{
    public Guid Id { get; set; }
    public decimal Amount { get; set; }
    public DateOnly Month { get; set; }
    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}