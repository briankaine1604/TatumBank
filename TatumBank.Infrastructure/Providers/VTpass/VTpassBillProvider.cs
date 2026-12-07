using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.BLL.BillPayments.Providers;
using TatumBank.Domain.Enums;

namespace TatumBank.Infrastructure.Providers.VTPass
{
    //Doyin was here.
    internal class VTpassBillProvider
    {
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
                Outcome = ProviderOutcome.Success, // <-- same here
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
    }
}
