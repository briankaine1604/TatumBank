
using Dapper;
using TatumBank.BLL.Accounts.Interface;
using TatumBank.Domain.Entities;
using TatumBank.Infrastructure.Database;

namespace TatumBank.Infrastructure.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly IDbSession _session;

        public AccountRepository(IDbSession session)
        {
            _session = session;
        }

        public async Task<Account?> GetByCustomerIdAsync(Guid customerId)
        {
            const string query = "SELECT * FROM Accounts WHERE CustomerId = @CustomerId";

            return await _session.Connection.QuerySingleOrDefaultAsync<Account>(
                query, new { CustomerId = customerId }, _session.Transaction);
        }

        public async Task<Account?> GetByAccountNumberAsync(string accountNumber)
        {
            const string query = "SELECT * FROM Accounts WHERE AccountNumber = @AccountNumber";

            return await _session.Connection.QuerySingleOrDefaultAsync<Account>(
                query, new { AccountNumber = accountNumber }, _session.Transaction);
        }

        public async Task<bool> AccountNumberExistsAsync(string accountNumber)
        {
            const string query = "SELECT COUNT(*) FROM Accounts WHERE AccountNumber = @AccountNumber";

            var count = await _session.Connection.ExecuteScalarAsync<int>(
                query, new { AccountNumber = accountNumber }, _session.Transaction);

            return count > 0;
        }

        public async Task AddAsync(Account account)
        {
            const string query = @"
                        INSERT INTO Accounts
                            (Id, AccountNumber, CustomerId, Balance, Status, CreatedAt)
                        VALUES
                            (@Id, @AccountNumber, @CustomerId, @Balance, @Status, @CreatedAt)";

            await _session.Connection.ExecuteAsync(query, account, _session.Transaction);
        }

        public async Task<Guid?> GetCustomerIdAsync(Guid accountId) =>
            await _session.Connection.QuerySingleOrDefaultAsync<Guid?>(
            "SELECT CustomerId FROM Accounts WHERE Id = @AccountId",
            new { AccountId = accountId }, _session.Transaction);
    }
}
