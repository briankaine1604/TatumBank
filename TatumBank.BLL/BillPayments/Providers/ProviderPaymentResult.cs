namespace TatumBank.BLL.BillPayments.Providers
{
    public class ProviderPaymentResult
    {
        public ProviderOutcome Outcome { get; set; }

        public string? ProviderReference { get; set; }

        public string? ProviderMessage { get; set; }

    }
}
