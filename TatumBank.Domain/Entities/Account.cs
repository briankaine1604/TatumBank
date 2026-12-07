using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
using TatumBank.Domain.Enums;

namespace TatumBank.Domain.Entities
{
    public sealed class Account
    {
        public Guid Id { get; }
        public string AccountNumber { get; }
        public Guid CustomerId { get; }
        public decimal Balance { get; private set; }
        public AccountStatus Status { get; private set; }
        public DateTime CreatedAt { get; }
    }
}
