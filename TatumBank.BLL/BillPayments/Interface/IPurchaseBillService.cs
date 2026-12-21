using TatumBank.BLL.BillPayments.DTOs;
using TatumBank.BLL.BillPayments.Models;
using TatumBank.BLL.BillPayments.Providers;
using TatumBank.BLL.Common;
using TatumBank.Domain.Enums;

namespace TatumBank.BLL.BillPayments.Interface
{
    public interface IPurchaseBillService
    {
        Task<Result<BillPaymentResponseDto>> AirtimePurchaseAsync(Guid customerId, AirtimePurchaseRequestDto request);

        Task<Result<BillPaymentResponseDto>> DataPurchaseAsync(Guid customerId, DataPurchaseRequestDto request);

        Task<Result<BillPaymentResponseDto>> CheckStatusAsync(string requestId);

        Task<List<BillPaymentResponseDto>> CheckOpenPaymentsAsync();

        Task<Result<IReadOnlyList<DataPlanDto>>> GetDataPlansAsync(Network network);
    }
}
