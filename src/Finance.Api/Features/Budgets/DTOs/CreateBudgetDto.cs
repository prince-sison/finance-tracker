namespace Finance.Api.Features.Budgets.DTOs;

public sealed class CreateBudgetDto
{
    public required Guid CategoryId { get; set; }
    public required decimal Amount { get; set; }
    public required DateOnly Month { get; set; }
}