using Dapper;
using TatumBank.BLL.Customers.Interface;
using TatumBank.Domain.Entities;
using TatumBank.Infrastructure.Database;


namespace TatumBank.Infrastructure.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {

        private readonly IDbSession _session;
        public CustomerRepository(IDbSession session)
        {
            _session = session;
        }

        public async Task<Customer?> GetByEmailAsync(string email)
        {
            const string query = "SELECT * FROM Customers WHERE Email = @Email";
            return await _session.Connection.QuerySingleOrDefaultAsync<Customer>
                (query, new { Email = email },_session.Transaction);
        }

        public async Task<Customer?> GetByIdAsync(Guid id)
        {
            const string query = "SELECT * FROM Customers WHERE Id = @Id";
            return await _session.Connection.QuerySingleOrDefaultAsync<Customer>
                (query, new { Id = id }, _session.Transaction);
        }

        public async Task<bool> IsEmailTakenAsync(string email)
        {
            const string query = "SELECT COUNT(*) FROM Customers WHERE Email = @Email";
            var count = await _session.Connection.ExecuteScalarAsync<int>(query, new { Email = email }, _session.Transaction);
            return count > 0;
        }

        public async Task AddAsync(Customer customer)
        {
            const string query = @"
        INSERT INTO Customers
            (Id, Email, FirstName, LastName, PhoneNumber, PasswordHash, FailedLoginAttempts, LockedUntil, CreatedAt)
        VALUES
            (@Id, @Email, @FirstName, @LastName, @PhoneNumber, @PasswordHash, @FailedLoginAttempts, @LockedUntil, @CreatedAt)";
            await _session.Connection.ExecuteAsync(query, customer, _session.Transaction);

        }

        public async Task UpdateAsync(Customer customer)
        {
            const string query = @"
                UPDATE Customers
                SET FirstName = @FirstName,
                    LastName = @LastName,
                    PhoneNumber = @PhoneNumber,
                    PasswordHash = @PasswordHash,
                    FailedLoginAttempts = @FailedLoginAttempts,
                    LockedUntil = @LockedUntil
                WHERE Id = @Id";

            var rows = await _session.Connection.ExecuteAsync(query, customer, _session.Transaction);
            if (rows == 0)
                throw new InvalidOperationException("Customer not found.");
        }
    }
}
