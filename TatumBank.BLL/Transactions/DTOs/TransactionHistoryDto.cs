using System;
using System.Collections.Generic;
using System.Text;

namespace TatumBank.BLL.Transactions.DTOs
{
    public record TransactionHistoryDto
    (
        Guid Id,
        Guid AccountId,
        string Type,
        string Category,
        decimal Amount,
        decimal BalanceAfter,
        string Reference,
        string? Description,
        DateTime CreatedAt
    );
}
