using Finance.Api.Features.Transactions.Enums;

namespace Finance.Api.Features.Categories.DTOs;

public sealed record CategoryDto(
    Guid Id,
    string Name,
    TransactionType Type,
    string Color,
    bool IsActive);
