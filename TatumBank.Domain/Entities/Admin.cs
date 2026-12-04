using System;
using System.Collections.Generic;
using System.Text;

namespace TatumBank.Domain.Entities
{
    public class Admin
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? DisabledAt { get; set; }

        public ICollection<ProviderSwitchLog> ProviderSwitchLogs { get; set; } = new List<ProviderSwitchLog>();
    }
}
