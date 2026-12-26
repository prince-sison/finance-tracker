using Finance.Api.Features.Transactions.Enums;

namespace Finance.Api.Features.Transactions.DTOs;

public sealed record TransactionDto(
    Guid Id,
    decimal Amount,
    TransactionType Type,
    DateOnly Date,
    string? Note,
    Guid CategoryId,
    string CategoryName,
    string? CategoryColor);