using TatumBank.Domain.Enums;

namespace TatumBank.BLL.BillPayments.Providers
{
    public interface IBillProvider
    {
        Task<ProviderPaymentResult> BuyAsync(ProviderPaymentRequest providerPaymentRequest);
        Task<ProviderPaymentResult> CheckStatusAsync(string requestId);
        Task<List<DataPlanDto>> ListDataPlansAsync(Network network);

        BillProvider Provider { get; }
    }
}
