using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.Domain.Enums;

namespace TatumBank.Domain.Entities
{
    public class Transaction
    {
        public Guid Id { get; set; }
        public Guid AccountId { get; set; }
        public TransactionType Type { get; set; }
        public TransactionCategory Category { get; set; }
        public decimal Amount { get; set; }
        public decimal BalanceAfter { get; set; }
        public string Reference { get; set; } = string.Empty;
        public string? Description { get; set; }
        public Guid? TransferId { get; set; }
        public Guid? BillPaymentId { get; set; }

        public DateTime CreatedAt { get; set; }

        public Account Account { get; set; } = null!;
        public Transfer? Transfer { get; set; }
        public BillPayment? BillPayment { get; set; }
    }
}
