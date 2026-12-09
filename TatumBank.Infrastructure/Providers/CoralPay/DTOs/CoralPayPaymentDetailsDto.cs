using System;
using System.Collections.Generic;
using System.Text;

namespace TatumBank.Infrastructure.Providers.CoralPay.DTOs
{
    public class CoralPayPaymentDetailsDto
    {
        public string? PaymentReference { get; set; }
        public string? TransactionId { get; set; }
        public string? VendStatus { get; set; }
        public string? Narration { get; set; }
        public string? StatusCode { get; set; }
        public string? CustomerMessage { get; set; }
    }
}
