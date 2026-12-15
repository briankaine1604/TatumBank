using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.BLL.Transactions.DTOs;
using TatumBank.BLL.Transactions.Models;

namespace TatumBank.BLL.Transactions.Service
{
    public interface ITransactionService
    {
        Task<IReadOnlyList<TransactionHistoryDto>> GetHistoryAsync(Guid customerId, int page, int pageSize);
        
        Task<TransactionHistoryDto?> GetByIdAsync(Guid transactionId);
        Task<TransactionResult> DepositAsync(Guid CustomerId, TransactionRequestDto request);

        Task<TransactionResult> WithdrawAsync(Guid customerId, TransactionRequestDto request);

        Task<BalanceResult> GetBalanceAsync(Guid customerId);
    }
}
