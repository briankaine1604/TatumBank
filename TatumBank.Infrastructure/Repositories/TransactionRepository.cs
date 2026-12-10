using Dapper;
using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.BLL.Transactions.Interface;
using TatumBank.Domain.Entities;
using TatumBank.Domain.Enums;
using TatumBank.Infrastructure.Database;

namespace TatumBank.Infrastructure.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly IDbSession _session;

        public TransactionRepository(IDbSession session)
        {
            _session = session;
        }

        public async Task<Transaction?> GetByIdAsync(Guid id)
        {
            var row = await _session.Connection.QuerySingleOrDefaultAsync<TransactionRow>(
                SelectColumns + " WHERE Id = @Id",
                new { Id = id }, _session.Transaction);

            return row?.ToEntity();
        }

        public async Task<IReadOnlyList<Transaction>> GetByAccountIdAsync(Guid accountId, int page, int pageSize)
        {
            var rows = await _session.Connection.QueryAsync<TransactionRow>(
                SelectColumns + @"
             WHERE AccountId = @AccountId
             ORDER BY CreatedAt DESC
             OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY",
                new { AccountId = accountId, Skip = (page - 1) * pageSize, Take = pageSize },
                _session.Transaction);

            return rows.Select(r => r.ToEntity()).ToList();
        }

        private const string SelectColumns = @"
        SELECT Id, AccountId, Type, Category, Amount, BalanceAfter, Reference,
               Description, TransferId, BillPaymentId, CreatedAt
        FROM Transactions";
        private sealed class TransactionRow
        {
            public Guid Id { get; set; }
            public Guid AccountId { get; set; }
            public int Type { get; set; }
            public int Category { get; set; }
            public decimal Amount { get; set; }
            public decimal BalanceAfter { get; set; }
            public string Reference { get; set; } = string.Empty;
            public string? Description { get; set; }
            public Guid? TransferId { get; set; }
            public Guid? BillPaymentId { get; set; }
            public DateTime CreatedAt { get; set; }

            public Transaction ToEntity() => new Transaction
            {
                Id = Id,
                AccountId = AccountId,
                Type = (TransactionType)Type,
                Category = (TransactionCategory)Category,
                Amount = Amount,
                BalanceAfter = BalanceAfter,
                Reference = Reference,
                Description = Description,
                TransferId = TransferId,
                BillPaymentId = BillPaymentId,
                CreatedAt = CreatedAt
            };
        }

        public async Task<IReadOnlyList<Transaction>> GetByCustomerIdAsync(Guid customerId, int page, int pageSize)
        {
            var rows = await _session.Connection.QueryAsync<TransactionRow>(@"
            SELECT t.Id, t.AccountId, t.Type, t.Category, t.Amount, t.BalanceAfter,
                   t.Reference, t.Description, t.TransferId, t.BillPaymentId, t.CreatedAt
            FROM Transactions t
            INNER JOIN Accounts a ON a.Id = t.AccountId
            WHERE a.CustomerId = @CustomerId
            ORDER BY t.CreatedAt DESC
            OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY",
                    new { CustomerId = customerId, Skip = (page - 1) * pageSize, Take = pageSize },
                    _session.Transaction);

            return rows.Select(r => r.ToEntity()).ToList();
        }
        public Task AddAsync(Transaction transaction)
        {
            const string sql = """
                INSERT INTO Transactions (Id, AccountId, Type, Category, Amount, BalanceAfter, Reference, Description, TransferId, BillPaymentId, CreatedAt)
                VALUES (@Id, @AccountId, @Type, @Category, @Amount, @BalanceAfter, @Reference, @Description, @TransferId, @BillPaymentId, @CreatedAt)
                """;
            return _session.Connection.ExecuteAsync(sql, transaction, _session.Transaction);
        }

        public async Task<decimal?> CreditAsync(Guid accountId, decimal amount)
        {
            const string sql = """
                UPDATE Accounts
                SET Balance = Balance + @Amount
                OUTPUT inserted.Balance
                WHERE Id = @Id AND Status <> @Closed
                """;

            return await _session.Connection.ExecuteScalarAsync<decimal?>( sql, new { Id = accountId, Amount = amount, Closed = (int)AccountStatus.Closed }, _session.Transaction);
        }

        public async Task<decimal?> DebitAsync(Guid accountId, decimal amount)
        {
            const string sql = """
                UPDATE Accounts
                SET Balance = Balance - @Amount
                OUTPUT inserted.Balance
                WHERE Id = @Id AND Status = @Active AND Balance >= @Amount
                """;
            return await _session.Connection.ExecuteScalarAsync<decimal?>( sql, new { Id = accountId, Amount = amount, Active = (int)AccountStatus.Active }, _session.Transaction);
        }
    }
}
