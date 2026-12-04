using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.Domain.Enums;

namespace TatumBank.Domain.Entities
{
    public class ProviderSettings
    {
        public int Id { get; set; } = 1;
        public BillProvider ActiveProvider { get; set; }
        public Guid? UpdatedByAdminId { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Admin? UpdatedByAdmin { get; set; }
    }
}
