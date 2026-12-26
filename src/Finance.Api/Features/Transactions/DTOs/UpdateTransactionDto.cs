using Finance.Api.Features.Transactions.Enums;

namespace Finance.Api.Features.Transactions.DTOs;

public sealed class UpdateTransactionDto
{
    public required decimal Amount { get; set; }
    public required TransactionType Type { get; set; }
    public required DateOnly Date { get; set; }
    public required Guid CategoryId { get; set; }
    public string? Note { get; set; }
}