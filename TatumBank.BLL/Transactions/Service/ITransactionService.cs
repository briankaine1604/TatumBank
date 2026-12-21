using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.BLL.Common;
using TatumBank.BLL.Transactions.DTOs;
using TatumBank.BLL.Transactions.Models;
using TatumBank.Domain.Entities;

namespace TatumBank.BLL.Transactions.Service
{
    public interface ITransactionService
    {
        Task<IReadOnlyList<TransactionHistoryDto>> GetHistoryAsync(Guid customerId, int page, int pageSize);
        
        Task<TransactionHistoryDto?> GetByIdAsync(Guid transactionId);
        Task<Result<TransactionResponseDto>> DepositAsync(Guid CustomerId, TransactionRequestDto request);

        Task<Result<TransactionResponseDto>> WithdrawAsync(Guid customerId, TransactionRequestDto request);

        Task<Result<BalanceResponseDto>> GetBalanceAsync(Guid customerId);
        Task<Result<MyAccountResponseDto>> MyAcountAsync(Guid customerId);
    }
}
