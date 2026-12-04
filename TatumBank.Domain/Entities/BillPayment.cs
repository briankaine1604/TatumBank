using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;
using TatumBank.Domain.Enums;

namespace TatumBank.Domain.Entities
{
    public class BillPayment
    {
        public Guid Id { get; set; }
        public Guid AccountId { get; set; }
        public BillType BillType { get; set; }
        public BillProvider Provider { get; set; }
        public Network Network { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string? DataPlanCode { get; set; }
        public decimal Amount { get; set; }
        public BillPaymentStatus Status { get; set; } = BillPaymentStatus.Pending;
        public string RequestId { get; set; } = string.Empty;
        public string ClientReference { get; set; } = string.Empty;
        public string? ProviderReference { get; set; }
        public string? ProviderMessage { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public Account Account { get; set; } = null!;
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
