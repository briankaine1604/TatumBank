using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using TatumBank.BLL.BillPayments.Providers;
using TatumBank.Domain.Enums;

namespace TatumBank.Infrastructure.Providers.VTpass
{
    public class VTpassBillProvider : IBillProvider
    {

        private readonly HttpClient _http;

        public VTpassBillProvider(HttpClient http)
        {
            _http = http;
        }
        public BillProvider Provider => BillProvider.VTpass;

        public Task<ProviderPaymentResult> BuyAsync(ProviderPaymentRequest r)
        {
            var payload = new Dictionary<string, object?>
            {
                ["request_id"] = r.RequestId,
                ["serviceID"] = ToService(r.BillType, r.Network),
                ["amount"] = r.Amount,
                ["phone"] = r.PhoneNumber
            };

            if (r.BillType == BillType.Data)
            {
                payload["billersCode"] = r.PhoneNumber;
                payload["variation_code"] = r.DataPlanCode;
            }

            return SendAsync("pay", payload);
        }

        private async Task<ProviderPaymentResult> SendAsync(string path, object payload)
        {
            string body;
            try
            {
                var response = await _http.PostAsJsonAsync(path, payload);
                body = await response.Content.ReadAsStringAsync();
            }
            catch (HttpRequestException)
            {
                return new ProviderPaymentResult { Outcome = ProviderOutcome.Unknown, ProviderMessage = "Could not reach the provider." };
            }
            catch (TaskCanceledException)
            {
                return new ProviderPaymentResult { Outcome = ProviderOutcome.Unknown, ProviderMessage = "The provider did not respond in time." };
            }

            return MapResponse(body);
        }

       

        public Task<ProviderPaymentResult> CheckStatusAsync(string requestId) 
            => SendAsync("requery", new { request_id = requestId });

        public async Task<List<DataPlanDto>> ListDataPlansAsync(Network network)
        {
            var body = await GetAsync($"service-variations?serviceID={ToService(BillType.Data, network)}");

            var reply = JsonSerializer.Deserialize<VTpassReply>(body);

            var plans = new List<DataPlanDto>();
            foreach (var v in reply?.Content?.Variations ?? [])
                plans.Add(new DataPlanDto { Code = v.Code, Name = v.Name, Price = decimal.Parse(v.Amount) });

            return plans;
        }

        
        private async Task<string> GetAsync(string path)
        {
            var response = await _http.GetAsync(path);
            return await response.Content.ReadAsStringAsync();
        }


        private static string ToService(BillType type, Network network)
        {
            var id = network switch
            {
                Network.Mtn => "mtn",
                Network.Glo => "glo",
                Network.Airtel => "airtel",
                Network.NineMobile => "etisalat",
                _ => throw new ArgumentOutOfRangeException(nameof(network))
            };
            return type == BillType.Data ? id + "-data" : id;
        }


        //For normalizing the provider response into our own model, so we can handle all providers the same way
        private static ProviderPaymentResult MapResponse(string body)
        {
            VTpassReply? reply;
            try { reply = JsonSerializer.Deserialize<VTpassReply>(body); }
            catch (JsonException) { return new ProviderPaymentResult { Outcome = ProviderOutcome.Unknown }; }

            var tx = reply?.Content?.Transactions;

            return new ProviderPaymentResult
            {
                Outcome = MapOutcome(reply?.Code, tx?.Status),
                ProviderReference = tx?.TransactionId,
                ProviderMessage = reply?.ResponseDescription
            };
        }

        private static ProviderOutcome MapOutcome(string? code, string? status) => code switch
        {
            // 000 means "processed" - the transaction status says what happened
            "000" => status?.ToLowerInvariant() switch
            {
                "delivered" => ProviderOutcome.Success,
                "pending" or "initiated" => ProviderOutcome.Pending,
                _ => ProviderOutcome.Unknown
            },

            // provider is still working on it
            "099" or "089" => ProviderOutcome.Pending,

            // definite no: nothing was delivered, or it went back to the wallet
            "016" or "091" or "040" => ProviderOutcome.Failed,

            // requery only: VTpass never saw this request id, so nothing was bought
            "015" => ProviderOutcome.Failed,

            // credentials or request id are wrong: every future call fails the same way
            "085" or "087" => throw new InvalidOperationException($"VTpass rejected our request setup (code {code})."),

            // anything else: we cannot tell, so requery
            _ => ProviderOutcome.Unknown
        };

        private record VTpassReply(
            [property: JsonPropertyName("code")] string? Code,
            [property: JsonPropertyName("response_description")] string? ResponseDescription,
            [property: JsonPropertyName("content")] VTpassContent? Content);

        private record VTpassContent(
            [property: JsonPropertyName("transactions")] VTpassTransaction? Transactions,
            [property: JsonPropertyName("variations")] List<VTpassVariation>? Variations);

        private record VTpassVariation(
            [property: JsonPropertyName("variation_code")] string Code,
            [property: JsonPropertyName("name")] string Name,
            [property: JsonPropertyName("variation_amount")] string Amount);

        private record VTpassTransaction(
            [property: JsonPropertyName("status")] string? Status,
            [property: JsonPropertyName("transactionId")] string? TransactionId);
    }
}
