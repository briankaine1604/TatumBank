using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.BLL.Accounts.DTOs;

namespace TatumBank.BLL.Accounts.Interface
{
    public interface ITransactionHistoryService
    {
        Task<TransactionResponseDto?> GetByIdAsync(Guid transactionId);

        Task<IReadOnlyList<TransactionResponseDto>?> GetAccountHistoryAsync(
            Guid accountId, Guid requesterCustomerId, bool isAdmin, int page, int pageSize
        );
        Task<IReadOnlyList<TransactionResponseDto>> GetCustomerHistoryAsync(Guid customerId, int page, int pageSize);
    }
}
