using Dapper;
using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.BLL.Accounts.Models;
using TatumBank.BLL.Common.Interface;
using TatumBank.Domain.Entities;
using TatumBank.Domain.Enums;

namespace TatumBank.Infrastructure.Database
{
    public sealed class Ledger : ILedger
    {
        private readonly IDbSession _session;

        public Ledger(IDbSession session) => _session = session;

        public Task<AccountMovementOutcome> DebitAsync(
            Guid accountId, decimal amount, TransactionCategory category, string reference,
            string? description = null, Guid? transferId = null, Guid? billPaymentId = null) =>
            MoveAsync(TransactionType.Debit, accountId, amount, category, reference,
                      description, transferId, billPaymentId);

        public Task<AccountMovementOutcome> CreditAsync(
            Guid accountId, decimal amount, TransactionCategory category, string reference,
            string? description = null, Guid? transferId = null, Guid? billPaymentId = null) =>
            MoveAsync(TransactionType.Credit, accountId, amount, category, reference,
                      description, transferId, billPaymentId);
    
        public async Task<AccountMovementOutcome> CollectBillPaymentAsync(
            Guid customerAccountId, BillProvider provider, decimal amount,
            string reference, string? description, Guid billPaymentId)
        {
            var customerSide = await DebitAsync(customerAccountId, amount,
                TransactionCategory.BillPayment, reference, description, billPaymentId: billPaymentId);

            if (!customerSide.IsSuccess)
                return customerSide;

            await PostToLedgerAccountAsync(CollectionAccountCode(provider), TransactionType.Credit,
                amount, TransactionCategory.BillPayment, reference, description, billPaymentId);

            return customerSide;
        }

        public async Task<AccountMovementOutcome> RefundBillPaymentAsync(
            Guid customerAccountId, BillProvider provider, decimal amount,
            string reference, string? description, Guid billPaymentId)
        {
            var customerSide = await CreditAsync(customerAccountId, amount,
                TransactionCategory.Refund, reference, description, billPaymentId: billPaymentId);

            if (!customerSide.IsSuccess)
                return customerSide;

            await PostToLedgerAccountAsync(CollectionAccountCode(provider), TransactionType.Debit,
                amount, TransactionCategory.Refund, reference, description, billPaymentId);

            return customerSide;
        }

        private static string CollectionAccountCode(BillProvider provider) => provider switch
        {
            BillProvider.VTpass => "COLL-VTPASS",
            BillProvider.CoralPay => "COLL-CORALPAY",
            _ => throw new ArgumentOutOfRangeException(nameof(provider), provider, "No collection account for this provider.")
        };

        private async Task PostToLedgerAccountAsync(
            string code, TransactionType type, decimal amount, TransactionCategory category,
            string reference, string? description, Guid? billPaymentId)
        {
            var tx = _session.Transaction
                ?? throw new InvalidOperationException(
                    "The ledger must run inside a database transaction. Begin one first.");
            var conn = _session.Connection;

            var account = await conn.QuerySingleOrDefaultAsync<LedgerAccount>(
                type == TransactionType.Debit ? LedgerDebitSql : LedgerCreditSql,
                new { Code = code, Amount = amount }, tx);

            if (account is null)
                throw new InvalidOperationException(
                    $"Could not post a {type} of {amount} to ledger account {code}. " +
                    "Check that script 012 has run and the account has enough balance.");

            var entry = new LedgerEntry
            {
                LedgerAccountId = account.Id,
                Type = type,
                Category = category,
                Amount = amount,
                BalanceAfter = account.Balance,
                Reference = reference,
                Description = description,
                BillPaymentId = billPaymentId
            };

            await conn.ExecuteAsync(InsertLedgerEntrySql, new
            {
                entry.Id,
                entry.LedgerAccountId,
                Type = (int)entry.Type,
                Category = (int)entry.Category,
                entry.Amount,
                entry.BalanceAfter,
                entry.Reference,
                entry.Description,
                entry.BillPaymentId,
                entry.CreatedAt
            }, tx);
        }

        private const string LedgerCreditSql = @"
        UPDATE LedgerAccounts
        SET Balance = Balance + @Amount
        OUTPUT INSERTED.Id, INSERTED.Code, INSERTED.Name, INSERTED.Balance, INSERTED.CreatedAt
        WHERE Code = @Code;";

        private const string LedgerDebitSql = @"
        UPDATE LedgerAccounts
        SET Balance = Balance - @Amount
        OUTPUT INSERTED.Id, INSERTED.Code, INSERTED.Name, INSERTED.Balance, INSERTED.CreatedAt
        WHERE Code = @Code AND Balance >= @Amount;";

        private const string InsertLedgerEntrySql = @"
        INSERT INTO LedgerEntries
            (Id, LedgerAccountId, Type, Category, Amount, BalanceAfter, Reference,
             Description, BillPaymentId, CreatedAt)
        VALUES
            (@Id, @LedgerAccountId, @Type, @Category, @Amount, @BalanceAfter, @Reference,
             @Description, @BillPaymentId, @CreatedAt);";

        private async Task<AccountMovementOutcome> MoveAsync(
            TransactionType type, Guid accountId, decimal amount, TransactionCategory category,
            string reference, string? description, Guid? transferId, Guid? billPaymentId)
        {
            ValidateAmount(amount);

            var tx = _session.Transaction
                ?? throw new InvalidOperationException(
                    "The ledger must run inside a database transaction. Begin one first.");
            var conn = _session.Connection;

            // Stop charging multiple times on retries
            var alreadyUsed = await conn.ExecuteScalarAsync<int?>(
                "SELECT 1 FROM Transactions WHERE Reference = @Reference",
                new { Reference = reference }, tx);
            if (alreadyUsed.HasValue)
                return AccountMovementOutcome.Fail(AccountMovementStatus.DuplicateReference);

            var balanceAfter = await conn.QuerySingleOrDefaultAsync<decimal?>(
                type == TransactionType.Debit ? DebitSql : CreditSql,
                new
                {
                    AccountId = accountId,
                    Amount = amount,
                    Active = (int)AccountStatus.Active,
                    Closed = (int)AccountStatus.Closed
                }, tx);

            if (balanceAfter is null)
                return AccountMovementOutcome.Fail(await DiagnoseAsync(type, accountId));

            // Write the statement line.
            var transaction = new Transaction
            {
                AccountId = accountId,
                Type = type,
                Category = category,
                Amount = amount,
                BalanceAfter = balanceAfter.Value,
                Reference = reference,
                Description = description,
                TransferId = transferId,
                BillPaymentId = billPaymentId
            };

            await conn.ExecuteAsync(InsertSql, new
            {
                transaction.Id,
                transaction.AccountId,
                Type = (int)transaction.Type,
                Category = (int)transaction.Category,
                transaction.Amount,
                transaction.BalanceAfter,
                transaction.Reference,
                transaction.Description,
                transaction.TransferId,
                transaction.BillPaymentId,
                transaction.CreatedAt
            }, tx);

            return AccountMovementOutcome.Success(transaction);
        }

        // Only work if the account is Active and has enough money.
        private const string DebitSql = @"
        UPDATE Accounts
        SET Balance = Balance - @Amount
        OUTPUT INSERTED.Balance
        WHERE Id = @AccountId AND Status = @Active AND Balance >= @Amount;";

        // Works on any account that is not Closed.
        private const string CreditSql = @"
        UPDATE Accounts
        SET Balance = Balance + @Amount
        OUTPUT INSERTED.Balance
        WHERE Id = @AccountId AND Status <> @Closed;";

        private const string InsertSql = @"
        INSERT INTO Transactions
            (Id, AccountId, Type, Category, Amount, BalanceAfter, Reference,
             Description, TransferId, BillPaymentId, CreatedAt)
        VALUES
            (@Id, @AccountId, @Type, @Category, @Amount, @BalanceAfter, @Reference,
             @Description, @TransferId, @BillPaymentId, @CreatedAt);";

        // The update said "no". Find out why, so we can tell the caller.
        private async Task<AccountMovementStatus> DiagnoseAsync(TransactionType type, Guid accountId)
        {
            var status = await _session.Connection.QuerySingleOrDefaultAsync<int?>(
                "SELECT Status FROM Accounts WHERE Id = @AccountId",
                new { AccountId = accountId }, _session.Transaction);

            if (status is null) return AccountMovementStatus.AccountNotFound;

            if (type == TransactionType.Debit)
                return status != (int)AccountStatus.Active
                    ? AccountMovementStatus.AccountNotActive
                    : AccountMovementStatus.InsufficientFunds;

            return AccountMovementStatus.AccountNotActive; // credit refused = closed account
        }

        private static void ValidateAmount(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");
            if (decimal.Round(amount, 2) != amount)
                throw new ArgumentException("Amount cannot have more than 2 decimal places.", nameof(amount));
        }
    }
}
