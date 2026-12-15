using TatumBank.Domain.Enums;

namespace TatumBank.BLL.BillPayments.Providers
{
    public class ProviderPaymentRequest
    {
        public string RequestId { get; set; } = String.Empty;

        public decimal Amount { get; set; }

        public BillType BillType { get; set; }

        public Network Network { get; set; }

        public string PhoneNumber { get; set; } = String.Empty;

        public string? DataPlanCode { get; set; }
        public string CustomerName { get; set; } = String.Empty;

        public string Email { get; set; } = String.Empty;

        public string AccountNumber { get; set; } = String.Empty;
    }
}
