using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.Domain.Enums;

namespace TatumBank.Domain.Entities
{
    public class AccountStatusLog
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid AccountId { get; set; }
        public Guid AdminId { get; set; }
        public AccountStatus FromStatus { get; set; }
        public AccountStatus ToStatus { get; set; }
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;


    }
}
