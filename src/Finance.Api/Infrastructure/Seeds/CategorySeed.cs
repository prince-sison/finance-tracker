using Finance.Api.Features.Categories.Entity;
using Finance.Api.Features.Transactions.Enums;

namespace Finance.Api.Infrastructure.Seeds;

public static class CategorySeed
{
    // Dapat nasa itaas ng Data, kasi sunod-sunod ang pag-initialize ng static members
    private static readonly DateTime CreatedAt = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static Category[] Data { get; } =
    [
        Create("8f1c2a4e-1b6d-4f3a-9c21-5a7e0d2b1001", "Salary", TransactionType.Income, "#22C55E"),
        Create("8f1c2a4e-1b6d-4f3a-9c21-5a7e0d2b1002", "Other", TransactionType.Income, "#64748B"),
        Create("8f1c2a4e-1b6d-4f3a-9c21-5a7e0d2b1003", "Food", TransactionType.Expense, "#F97316"),
        Create("8f1c2a4e-1b6d-4f3a-9c21-5a7e0d2b1004", "Transportation", TransactionType.Expense, "#3B82F6"),
        Create("8f1c2a4e-1b6d-4f3a-9c21-5a7e0d2b1005", "Bills", TransactionType.Expense, "#EF4444"),
        Create("8f1c2a4e-1b6d-4f3a-9c21-5a7e0d2b1006", "Other", TransactionType.Expense, "#64748B")
    ];

    private static Category Create(string id, string name, TransactionType type, string color) => new()
    {
        Id = new Guid(id),
        Name = name,
        Type = type,
        Color = color,
        IsActive = true,
        CreatedAt = CreatedAt
    };
}