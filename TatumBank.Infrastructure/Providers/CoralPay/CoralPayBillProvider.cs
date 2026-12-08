using Microsoft.Extensions.Logging;
using TatumBank.BLL.BillPayments.Providers;
using TatumBank.Domain.Enums;

namespace TatumBank.Infrastructure.Providers.CoralPay
{
    public class CoralPayBillProvider : IBillProvider
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<CoralPayBillProvider> _logger;
        public CoralPayBillProvider(HttpClient httpClient, ILogger<CoralPayBillProvider> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public BillProvider Provider => BillProvider.CoralPay;
        private static readonly Dictionary<Network, (string BillerSlug, string AirtimeSlug)> Slugs = new()
        {
            [Network.Mtn] = ("MTN_NIGERIA", "MTN_VTU"),
            [Network.Airtel] = ("AIRTEL_NIGERIA", "AIRTEL_VTU"),
            [Network.Glo] = ("GLO_NIGERIA", "GLO_VTU"),
            [Network.NineMobile] = ("9MOBILE_NIGERIA", "9MOBILE_VTU"),
        };
        public Task<ProviderPaymentResult> BuyAsync(ProviderPaymentRequest providerPaymentRequest)
        {
            throw new NotImplementedException();
        }

        public Task<ProviderPaymentResult> CheckStatusAsync(string requestId)
        {
            throw new NotImplementedException();
        }

        public Task<List<DataPlanDto>> ListDataPlansAsync(Network network)
        {
            throw new NotImplementedException();
        }
    }
}
