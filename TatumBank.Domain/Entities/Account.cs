using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;
using TatumBank.Domain.Enums;

namespace TatumBank.Domain.Entities
{
    public class Account
    {
        public Guid Id { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public Guid CustomerId { get; set; }
        public decimal Balance { get; set; }
        public AccountStatus Status { get; set; } = AccountStatus.Active;
        public DateTime CreatedAt { get; set; }

        public Customer Customer { get; set; } = null!;
        public ICollection<Transfer> Transfers { get; set; } = new List<Transfer>();
        public ICollection<BillPayment> BillPayments { get; set; } = new List<BillPayment>();
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
