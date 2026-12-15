using Microsoft.Extensions.Logging;
using System.Net.Http.Json;
using System.Text.Json;
using TatumBank.BLL.BillPayments.Providers;
using TatumBank.Domain.Enums;
using TatumBank.Infrastructure.Providers.CoralPay.DTOs;

namespace TatumBank.Infrastructure.Providers.CoralPay
{
    public class CoralPayBillProvider : IBillProvider
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<CoralPayBillProvider> _logger;
        private const string NotConfirmedMessage = "We couldn't confirm your purchase yet. We'll check and update you shortly.";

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

        public async Task<List<DataPlanDto>> ListDataPlansAsync(Network network)
        {
            var billerSlug = Slugs[network].BillerSlug;
            var path = $"packages/biller/slug/{billerSlug}";
            var reply = await _httpClient.GetFromJsonAsync<CoralPayResponseDto<List<CoralPayPackageDto>>>(path);

            if (reply == null || reply.ResponseCode != "00" || reply.ResponseData == null)
            {
                _logger.LogWarning("CoralPay data plans failed for {Network}: {Message}", network, reply?.Message);
                return new List<DataPlanDto>();
            }

            return reply.ResponseData
                .Where(p => p.Slug != null && p.Amount != null)
                .Select(p => new DataPlanDto
                {
                    Code = p.Slug!,
                    Name = p.Name?.Trim() ?? p.Slug!,
                    Price = p.Amount!.Value
                })
                .ToList();
        }

        private static ProviderOutcome MapOutcome(string? code, string? vendStatus) => code switch
        {
            "00" => vendStatus == "CONFIRMED"
                ? ProviderOutcome.Success
                : ProviderOutcome.Pending,

            "06" or "25" => ProviderOutcome.Failed,

            "09" or "68" => ProviderOutcome.Pending,

            _ => ProviderOutcome.Unknown
        };

        public async Task<ProviderPaymentResult> BuyAsync(ProviderPaymentRequest providerPaymentRequest)
        {
            // 1. Pick the package slug: fixed slug for airtime, the chosen plan for data
            var packageSlug = providerPaymentRequest.BillType == BillType.Airtime
                ? Slugs[providerPaymentRequest.Network].AirtimeSlug
                : providerPaymentRequest.DataPlanCode;

            if (string.IsNullOrWhiteSpace(packageSlug))
            {
                return new ProviderPaymentResult
                {
                    Outcome = ProviderOutcome.Failed,
                    ProviderMessage = "No data plan was chosen."
                };
            }

            // 2. Build what CoralPay expects
            var body = new CoralPayPaymentRequestDto
            {
                PaymentReference = providerPaymentRequest.RequestId,
                TranId = providerPaymentRequest.RequestId,
                CustomerId = providerPaymentRequest.PhoneNumber,
                PackageSlug = packageSlug,
                PhoneNumber = providerPaymentRequest.PhoneNumber,
                Amount = providerPaymentRequest.Amount,
                CustomerName = providerPaymentRequest.CustomerName,
                Email = providerPaymentRequest.Email,
                AccountNumber = providerPaymentRequest.AccountNumber
            };

            // 3. Send it and read the reply
            try
            {
                var response = await _httpClient.PostAsJsonAsync("transactions/process-payment", body);

                if (!response.IsSuccessStatusCode)
                {
                    var status = (int)response.StatusCode;
                    var errorBody = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning("CoralPay payment {RequestId} returned HTTP {Status}: {Body}",
                        providerPaymentRequest.RequestId, status, errorBody);
                    return status is 400 or 422
                        ? new ProviderPaymentResult { Outcome = ProviderOutcome.Failed, ProviderMessage = "CoralPay rejected the request." }
                        : Unknown(NotConfirmedMessage);
                }

                var reply = await response.Content.ReadFromJsonAsync<CoralPayResponseDto<CoralPayPaymentDetailsDto>>();
                var result = ToResult(reply);

                if (result.Outcome != ProviderOutcome.Success)
                    _logger.LogWarning("CoralPay payment {RequestId}: code {Code}, outcome {Outcome}, message {Message}",
                        providerPaymentRequest.RequestId, reply?.ResponseCode, result.Outcome, reply?.Message);

                return result;
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
            {
                _logger.LogWarning(ex, "CoralPay payment {RequestId} could not be confirmed",
                    providerPaymentRequest.RequestId);
                return Unknown(NotConfirmedMessage);
            }
        }

        // Turns CoralPay's reply into result. Used by BuyAsync and CheckStatusAsync.
        private static ProviderPaymentResult ToResult(CoralPayResponseDto<CoralPayPaymentDetailsDto>? reply)
        {
            if (reply == null)
            {
                return Unknown(NotConfirmedMessage);
            }

            return new ProviderPaymentResult
            {
                Outcome = MapOutcome(reply.ResponseCode, reply.ResponseData?.VendStatus),
                ProviderReference = reply.ResponseData?.TransactionId,
                ProviderMessage = reply.ResponseData?.CustomerMessage
                                  ?? reply.ResponseData?.Narration
                                  ?? reply.Message
            };
        }
        private static ProviderPaymentResult Unknown(string message) => new()
        {
            Outcome = ProviderOutcome.Unknown,
            ProviderMessage = message
        };

        public async Task<ProviderPaymentResult> CheckStatusAsync(string requestId)
        {
            var path = $"transactions/paymentlookup?referenceOrTransactionId={Uri.EscapeDataString(requestId)}";

            try
            {
                var response = await _httpClient.GetAsync(path);

                if (!response.IsSuccessStatusCode)
                {
                    var errorBody = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning("CoralPay lookup {RequestId} returned HTTP {Status}: {Body}",
                        requestId, (int)response.StatusCode, errorBody);
                    return Unknown("CoralPay did not respond properly.");
                }

                var reply = await response.Content.ReadFromJsonAsync<CoralPayResponseDto<CoralPayPaymentDetailsDto>>();
                return ToResult(reply);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
            {
                _logger.LogWarning(ex, "CoralPay lookup {RequestId} could not be completed", requestId);
                return Unknown("Could not check the payment with CoralPay.");
            }
        }
    }
}