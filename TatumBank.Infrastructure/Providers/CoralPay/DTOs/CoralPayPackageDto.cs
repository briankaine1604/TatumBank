using System;
using System.Collections.Generic;
using System.Text;

namespace TatumBank.Infrastructure.Providers.CoralPay.DTOs
{
    public class CoralPayPackageDto
    {
        public string? Name { get; set; }
        public string? Slug { get; set; }
        public decimal? Amount { get; set; }
    }
}
