using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.Domain.Enums;

namespace TatumBank.Domain.Entities
{
    public sealed class Transaction
    {
        public Guid Id { get; }
        public Guid AccountId { get; }
        public TransactionType Type { get; }
        public TransactionCategory Category { get; }
        public decimal Amount { get; }
        public decimal BalanceAfter { get; }
        public string Reference { get; }
        public string? Description { get; }
        public Guid? TransferId { get; }
        public Guid? BillPaymentId { get; }
        public DateTime CreatedAt { get; }
    }
}
