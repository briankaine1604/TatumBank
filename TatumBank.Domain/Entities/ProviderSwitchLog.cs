using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.Domain.Enums;

namespace TatumBank.Domain.Entities
{
    public class ProviderSwitchLog
    {
        public Guid Id { get; set; }
        public Guid AdminId { get; set; }
        public BillProvider FromProvider { get; set; }
        public BillProvider ToProvider { get; set; }
        public DateTime SwitchedAt { get; set; }

        public Admin Admin { get; set; } = null!;
    }
}
