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
