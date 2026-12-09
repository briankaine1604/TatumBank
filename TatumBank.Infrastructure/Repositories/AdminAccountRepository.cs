using Dapper;
using TatumBank.BLL.Admins.DTOs;
using TatumBank.BLL.Admins.Interface;
using TatumBank.Domain.Enums;
using TatumBank.Infrastructure.Database;

namespace TatumBank.Infrastructure.Repositories
{
    public class AdminAccountRepository : IAdminAccountRepository
    {
        private readonly IDbSession _session;

        public AdminAccountRepository(IDbSession session)
        {
            _session = session;
        }

        public async Task<AdminAccountResponseDto?> GetByAccountNumberAsync(string accountNumber)
        {
            const string query = @"
                SELECT a.Id AS AccountId, a.AccountNumber, a.Balance, a.Status, a.CreatedAt,
                       c.FirstName, c.LastName, c.Email
                FROM Accounts a
                JOIN Customers c ON c.Id = a.CustomerId
                WHERE a.AccountNumber = @AccountNumber";

            return await _session.Connection.QuerySingleOrDefaultAsync<AdminAccountResponseDto>(
                query, new { AccountNumber = accountNumber }, _session.Transaction);
        }

        public async Task<IEnumerable<AdminAccountResponseDto>> GetPagedAsync(int page, int pageSize)
        {
            const string query = @"
        SELECT a.Id AS AccountId, a.AccountNumber, a.Balance, a.Status, a.CreatedAt,
               c.FirstName, c.LastName, c.Email
        FROM Accounts a
        JOIN Customers c ON c.Id = a.CustomerId
        ORDER BY a.CreatedAt DESC, a.Id
        OFFSET @Skip ROWS
        FETCH NEXT @Take ROWS ONLY";

            return await _session.Connection.QueryAsync<AdminAccountResponseDto>(
                query,
                new { Skip = (page - 1) * pageSize, Take = pageSize },
                _session.Transaction);
        }

        public async Task<int> CountAsync()
        {
            const string query = "SELECT COUNT(*) FROM Accounts";

            return await _session.Connection.ExecuteScalarAsync<int>(query, null, _session.Transaction);
        }

        public async Task<bool> UpdateStatusAsync(string accountNumber, AccountStatus newStatus, AccountStatus expectedStatus)
        {
            const string query = @"
        UPDATE Accounts
        SET Status = @NewStatus
        WHERE AccountNumber = @AccountNumber AND Status = @ExpectedStatus";

            var rows = await _session.Connection.ExecuteAsync(
                query,
                new { AccountNumber = accountNumber, NewStatus = newStatus, ExpectedStatus = expectedStatus },
                _session.Transaction);

            return rows == 1;
        }

        public async Task<bool> CloseAsync(string accountNumber)
        {
            const string query = @"
        UPDATE Accounts
        SET Status = @Closed
        WHERE AccountNumber = @AccountNumber
          AND Status IN (@Active, @Frozen)
          AND Balance = 0";

            var rows = await _session.Connection.ExecuteAsync(
                query,
                new
                {
                    AccountNumber = accountNumber,
                    Closed = AccountStatus.Closed,
                    Active = AccountStatus.Active,
                    Frozen = AccountStatus.Frozen
                },
                _session.Transaction);

            return rows == 1;
        }
    }
}