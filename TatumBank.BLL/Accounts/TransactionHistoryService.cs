using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.BLL.Accounts.DTOs;
using TatumBank.BLL.Accounts.Interface;
using TatumBank.BLL.Accounts.Models;
using TatumBank.BLL.Common;
using TatumBank.BLL.Transactions.Interface;
using TatumBank.Domain.Entities;
using TatumBank.Domain.Enums;

namespace TatumBank.BLL.Accounts
{
    public class TransactionHistoryService : ITransactionHistoryService
    {
        private const int MaxPageSize = 100;

        private readonly ITransactionRepository _transactions;
        private readonly IAccountRepository _accounts;

        public TransactionHistoryService(ITransactionRepository transactions, IAccountRepository accounts)
        {
            _transactions = transactions;
            _accounts = accounts;
        }

        public async Task<Result<TransactionResponseDto>> GetByIdAsync(Guid transactionId)
        {
            var transaction = await _transactions.GetByIdAsync(transactionId);
            return transaction is null
                ? TransactionErrors.TransactionNotFound
                : Result<TransactionResponseDto>.Ok(ToResponse(transaction));
        }

        public async Task<Result<IReadOnlyList<TransactionResponseDto>>> GetAccountHistoryAsync(
            Guid accountId, Guid requesterCustomerId, bool isAdmin, int page, int pageSize)
        {
            var ownerId = await _accounts.GetCustomerIdAsync(accountId);

            if (ownerId is null || (!isAdmin && ownerId != requesterCustomerId))
                return TransactionErrors.AccountNotFound;

            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

            var list = await _transactions.GetByAccountIdAsync(accountId, page, pageSize);
            return Result<IReadOnlyList<TransactionResponseDto>>.Ok(list.Select(ToResponse).ToList());
        }

        private static TransactionResponseDto ToResponse(Transaction t) => new TransactionResponseDto
        {
            Id = t.Id,
            Type = t.Type,
            Category = t.Category,
            Amount = t.Amount,
            BalanceAfter = t.BalanceAfter,
            Reference = t.Reference,
            Description = t.Description,
            CreatedAt = TimeHelper.ToLagos(t.CreatedAt),
        };

        public async Task<Result<IReadOnlyList<TransactionResponseDto>>> GetCustomerHistoryAsync(Guid customerId, int page, int pageSize)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

            var list = await _transactions.GetByCustomerIdAsync(customerId, page, pageSize);
            return Result<IReadOnlyList<TransactionResponseDto>>.Ok(list.Select(ToResponse).ToList());
        }
    }
}
