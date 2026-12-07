using Dapper;
using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.BLL.Transfers.Interface;
using TatumBank.Domain.Entities;
using TatumBank.Domain.Enums;
using TatumBank.Infrastructure.Database;

namespace TatumBank.Infrastructure.Repositories
{
    public class TransferRepository : ITransferRepository
    {
        private readonly IDbSession _session;

        public TransferRepository(IDbSession session)
        {
            _session = session;
        }

        public Task AddTransactionAsync(Transaction transaction)
        {
            const string sql = """
                INSERT INTO Transactions (Id, AccountId, Type, Category, Amount, BalanceAfter, Reference, Description, TransferId, BillPaymentId, CreatedAt)
                VALUES (@Id, @AccountId, @Type, @Category, @Amount, @BalanceAfter, @Reference, @Description, @TransferId, @BillPaymentId, @CreatedAt)
                """;

            return _session.Connection.ExecuteAsync(sql, transaction, _session.Transaction);
        }

        public Task AddTransferAsync(Transfer transfer)
        {
            const string sql = """
                INSERT INTO Transfers (Id, SenderAccountId, ReceiverAccountNumber, Amount, Status,  ClientReference, Description, CreatedAt)
                VALUES (@Id, @SenderAccountId, @ReceiverAccountNumber, @Amount, @Status, @ClientReference, @Description, @CreatedAt)
                """;

            var added = _session.Connection.ExecuteAsync(sql, transfer, _session.Transaction);

            return added;
        }

        public async Task<bool> ClientReferenceExistsAsync(Guid senderAccountId, string clientReference)
        {
            const string sql = """
                SELECT COUNT(*) FROM Transfers
                WHERE SenderAccountId = @SenderAccountId AND ClientReference = @ClientReference
                """;

            var count =  await _session.Connection.ExecuteScalarAsync<int>(sql, new { SenderAccountId = senderAccountId, ClientReference = clientReference });

            return count > 0;
        }

        public Task<decimal?> CreditAsync(Guid accountId, decimal amount)
        {
            const string sql = """
                UPDATE Accounts
                SET Balance = Balance + @Amount
                OUTPUT inserted.Balance
                WHERE Id = @Id AND Status = @Active
                """;

            return _session.Connection.ExecuteScalarAsync<decimal?>(sql, new { Id = accountId, Amount = amount, Active = (int)AccountStatus.Active }, _session.Transaction);
        }

        public async Task<decimal?> DebitAsync(Guid accountId, decimal amount)
        {
            const string sql = """
                UPDATE Accounts
                SET Balance = Balance - @Amount
                OUTPUT inserted.Balance
                WHERE Id = @AccountId AND Status = @Active AND Balance >= @Amount
                """;

            return await _session.Connection.QuerySingleOrDefaultAsync<decimal?>(sql, new { AccountId = accountId, Amount = amount, Active = (int)AccountStatus.Active }, _session.Transaction);
        }
    }
}
