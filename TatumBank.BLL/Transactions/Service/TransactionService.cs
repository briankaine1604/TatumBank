using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.BLL.Accounts.Interface;
using TatumBank.BLL.Common;
using TatumBank.BLL.Common.Interface;
using TatumBank.BLL.Transactions.DTOs;
using TatumBank.BLL.Transactions.Interface;
using TatumBank.BLL.Transactions.Models;
using TatumBank.Domain.Entities;
using TatumBank.Domain.Enums;

namespace TatumBank.BLL.Transactions.Service
{
    public class TransactionService : ITransactionService
    {
        public async Task<IReadOnlyList<TransactionHistoryDto>> GetHistoryAsync(Guid customerId, int page, int pageSize)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var list = await _transactionRepository.GetByCustomerIdAsync(customerId, page, pageSize);
            return list.Select(ToHistoryDto).ToList();
        }

        public async Task<TransactionHistoryDto?> GetByIdAsync(Guid transactionId)
        {
            var transaction = await _transactionRepository.GetByIdAsync(transactionId);
            return transaction is null ? null : ToHistoryDto(transaction);
        }

        private static TransactionHistoryDto ToHistoryDto(Transaction t) => new(
            t.Id, t.AccountId, t.Type.ToString(), t.Category.ToString(),
            t.Amount, t.BalanceAfter, t.Reference, t.Description, t.CreatedAt);
        private readonly ITransactionRepository _transactionRepository;
        private readonly IAccountRepository _accountRepository;
        private readonly IUnitOfWork _unitOfWork;

        public TransactionService(ITransactionRepository transactionRepository, IAccountRepository accountRepository, IUnitOfWork unitOfWork)
        {
            _transactionRepository = transactionRepository;
            _accountRepository = accountRepository;
            _unitOfWork = unitOfWork;
        }
        public Task<TransactionResult> DepositAsync(Guid customerId, TransactionRequestDto request)
        {
            return ProcessAsync(customerId, request, TransactionCategory.Deposit);
        }

        public async Task<BalanceResult> GetBalanceAsync(Guid customerId)
        {
            var account = await _accountRepository.GetByCustomerIdAsync(customerId);
            if (account == null)
            {
                return new BalanceResult { Outcome = TransactionOutcome.AccountNotFound };
            }

            return new BalanceResult 
            { 
                Outcome = TransactionOutcome.Success, 
                Response = new BalanceResponseDto 
                { 
                    AccountNumber = account.AccountNumber, 
                    Balance = account.Balance, 
                    Status = account.Status 
                } 
            };
        }

        public async Task<Account> MyAcountAsync(Guid customerId)
        {
            var account = await _accountRepository.GetByCustomerIdAsync(customerId);
            if (account == null)
            {
                throw new Exception("Account not found.");
            }
            return account;
        }

        public Task<TransactionResult> WithdrawAsync(Guid customerId, TransactionRequestDto request)
        {
            return ProcessAsync(customerId, request, TransactionCategory.Withdrawal);
        }

        private async Task<TransactionResult> ProcessAsync(Guid customerId, TransactionRequestDto request, TransactionCategory category)
        {
            var isDeposit = category == TransactionCategory.Deposit;

            if(request.Amount <= 0 || decimal.Round(request.Amount, 2) != request.Amount)
                return new TransactionResult { Outcome = TransactionOutcome.InvalidAmount };

            var account = await _accountRepository.GetByCustomerIdAsync(customerId);

            if (account == null)
                return new TransactionResult { Outcome = TransactionOutcome.AccountNotFound };

            if (isDeposit ? account.Status == AccountStatus.Closed : account.Status != AccountStatus.Active)
                return new TransactionResult { Outcome = TransactionOutcome.AccountInactive };

            if (!isDeposit && account.Balance < request.Amount)
                return new TransactionResult { Outcome = TransactionOutcome.InsufficientFunds };

            var transaction = new Transaction
            {
                AccountId = account.Id,
                Type = isDeposit ? TransactionType.Credit : TransactionType.Debit,
                Category = category,
                Amount = request.Amount,
                Reference = (isDeposit ? $"DEP-{Guid.NewGuid():N}" : $"WDR-{Guid.NewGuid():N}")[..16].ToUpperInvariant(),
                Description = request.Description,
                CreatedAt = DateTime.UtcNow
            };

            _unitOfWork.Begin();
            try
            {
                var balance = isDeposit
                    ? await _transactionRepository.CreditAsync(account.Id, request.Amount)
                    : await _transactionRepository.DebitAsync(account.Id, request.Amount);

                if (balance == null)
                {
                    _unitOfWork.Rollback();
                    return new TransactionResult { Outcome = isDeposit ? TransactionOutcome.AccountInactive : TransactionOutcome.InsufficientFunds };
                }

                transaction.BalanceAfter = balance.Value;
                await _transactionRepository.AddAsync(transaction);

                _unitOfWork.Commit();
            }
            catch
            {
                _unitOfWork.Rollback();
                throw;
            }


            return new TransactionResult
            {
                Outcome = TransactionOutcome.Success,
                Response = new TransactionResponseDto
                {
                    Reference = transaction.Reference,
                    AccountNumber = account.AccountNumber,
                    Category = transaction.Category,
                    Amount = transaction.Amount,
                    BalanceAfter = transaction.BalanceAfter,
                    Description = transaction.Description ?? string.Empty,
                    CreatedAt = TimeHelper.ToLagos(transaction.CreatedAt)
                }
            };
        }
    }
}
