using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TatumBank.BLL.BillPayments.Providers;
using TatumBank.Domain.Enums;

namespace TatumBank.Infrastructure.Providers.VTpass
{
    public class VTpassBillProvider : IBillProvider
    {

        private readonly HttpClient _http;
        private readonly VTpassSettings _settings;

        private readonly ILogger _logger;


        public VTpassBillProvider(HttpClient http,IOptions<VTpassSettings> settings,ILogger<VTpassBillProvider> logger)
        {

            _http = http;
            _settings = settings.Value;
            _logger = logger;

        }
        public BillProvider Provider => BillProvider.VTpass;

        public Task<ProviderPaymentResult> BuyAsync(ProviderPaymentRequest providerPaymentRequest)
        {
            ArgumentNullException.ThrowIfNull(providerPaymentRequest);

            return Task.FromResult(new ProviderPaymentResult
            {
                Outcome = ProviderOutcome.Success, // <-- must match your ProviderOutcome enum
                ProviderReference = $"STUB-{providerPaymentRequest.RequestId}",
                ProviderMessage = "Stub: purchase simulated successfully."
            });
        }

        public Task<ProviderPaymentResult> CheckStatusAsync(string requestId)
        {
            return Task.FromResult(new ProviderPaymentResult
            {
                Outcome = ProviderOutcome.Success,
                ProviderReference = $"STUB-{requestId}",
                ProviderMessage = "Stub: transaction delivered."
            });
        }

        public Task<List<DataPlanDto>> ListDataPlansAsync(Network network)
        {
            var plans = new List<DataPlanDto>
        {
            new() { Code = $"STUB-{network}-1GB",  Name = $"{network} 1GB (30 days)",  Price = 500m  },
            new() { Code = $"STUB-{network}-2GB",  Name = $"{network} 2GB (30 days)",  Price = 1000m },
            new() { Code = $"STUB-{network}-5GB",  Name = $"{network} 5GB (30 days)",  Price = 2000m }
        };

            return Task.FromResult(plans);
        }

        private static ProviderOutcome MapOutcome(string? code, string? status) => code switch
        {
            "000" => status?.ToLowerInvariant() switch
            {
                "delivered" => ProviderOutcome.Success,
                "pending" or "initiated" => ProviderOutcome.Pending,
                _ => ProviderOutcome.Unknown   // 000 with a status we don't recognise
            },

            "099" or "089" => ProviderOutcome.Pending,

            // Clear "no": nothing was bought, or it was reversed to wallet
            "016" or "091" or "040" => ProviderOutcome.Failed,
            // Request rejected before purchase
            "010" or "011" or "012" or "013" or "017" or "018" or "019"
                or "031" or "032" or "034" or "035" => ProviderOutcome.Failed,

            // We can't be sure what happened. Requery, never auto-refund.
            "014" or "015" or "030" or "044" or "083" => ProviderOutcome.Unknown,

            // Our setup is wrong: throw
            "021" or "022" or "023" or "024" or "027" or "028" or "085" or "087"
                => throw new InvalidOperationException($"VTpass configuration problem (code {code})."),

            _ => ProviderOutcome.Unknown
        };
    }
}
