using TatumBank.BLL.BillPayments.DTOs;
using TatumBank.BLL.BillPayments.Models;

namespace TatumBank.BLL.BillPayments.Interface
{
    public interface IPurchaseBillService
    {
        Task<PurchaseBillResult> BuyAsync(Guid customerId, PurchaseBillRequestDto request);

        Task<PurchaseBillResult> CheckStatusAsync(string requestId);

        Task<List<BillPaymentResponseDto>> CheckOpenPaymentsAsync();
    }
}
