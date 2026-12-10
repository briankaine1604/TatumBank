using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.Domain.Enums;

namespace TatumBank.BLL.Transactions.DTOs
{
    public class TransactionResponseDto
    {
        public string Reference { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public TransactionCategory Category { get; set; }
        public decimal Amount { get; set; }
        public decimal BalanceAfter { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
