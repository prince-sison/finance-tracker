namespace Finance.Api.Features.Budgets.DTOs;

public sealed record BudgetDto(
    Guid Id,
    decimal Amount,
    DateOnly Month,
    Guid CategoryId,
    string CategoryName,
    string CategoryColor
);