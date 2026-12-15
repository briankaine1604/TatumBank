using TatumBank.BLL.BillPayments.DTOs;
using TatumBank.BLL.BillPayments.Models;
using TatumBank.BLL.BillPayments.Providers;
using TatumBank.Domain.Enums;

namespace TatumBank.BLL.BillPayments.Interface
{
    public interface IPurchaseBillService
    {
        //Task<PurchaseBillResult> BuyAsync(AirtimePurchaseRequestDto request);
        Task<PurchaseBillResult> AirtimePurchaseAsync(Guid customerId, AirtimePurchaseRequestDto request);

        Task<PurchaseBillResult> DataPurchaseAsync(Guid customerId, DataPurchaseRequestDto request);

        Task<PurchaseBillResult> CheckStatusAsync(string requestId);

        Task<List<BillPaymentResponseDto>> CheckOpenPaymentsAsync();

        Task<IReadOnlyList<DataPlanDto>> GetDataPlansAsync(Network network);
    }
}
