using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.BLL.Accounts.DTOs;
using TatumBank.BLL.Common;

namespace TatumBank.BLL.Accounts.Interface
{
    public interface ITransactionHistoryService
    {
        Task<Result<TransactionResponseDto>> GetByIdAsync(Guid transactionId);

        Task<Result<IReadOnlyList<TransactionResponseDto>>> GetAccountHistoryAsync(
            Guid accountId, Guid requesterCustomerId, bool isAdmin, int page, int pageSize
        );
        Task<Result<IReadOnlyList<TransactionResponseDto>>> GetCustomerHistoryAsync(Guid customerId, int page, int pageSize);
    }
}
