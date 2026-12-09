namespace TatumBank.Infrastructure.Providers.CoralPay.DTOs
{
    public class CoralPayPaymentRequestDto
    {
        public string PaymentReference { get; set; } = string.Empty;
        public string CustomerId { get; set; } = string.Empty;
        public string PackageSlug { get; set; } = string.Empty;
        public string Channel { get; set; } = "WEB";
        public string PhoneNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}
