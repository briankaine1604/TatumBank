using TatumBank.Domain.Entities;
using TatumBank.Domain.Enums;

namespace TatumBank.BLL.BillPayments.Interface
{
    public interface IBillPaymentRepository
    {
        Task AddAsync(BillPayment billPayment);
        Task UpdateAsync(BillPayment payment);
        Task<BillPayment?> GetByIdAsync(Guid id, Guid AccountId);
        Task<BillPayment?> GetByClientReferenceAsync(string clientReference, Guid AccountId);
        Task<BillPayment?> GetByRequestIdAsync(string requestId);
        Task<IReadOnlyList<BillPayment>> GetOpenAsync(int limit);
        Task<IReadOnlyList<BillPayment>> GetByAccountIdAsync(Guid accountId, int pageNumber, int pageSize);
        Task<IReadOnlyList<BillPayment>> GetByStatusAsync(Guid accountId, BillPaymentStatus status, int pageNumber, int pageSize);
    }
}
