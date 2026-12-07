using System;
using System.Collections.Generic;
using System.Text;
using Dapper;
using TatumBank.BLL.Admins.Interface;
using TatumBank.Domain.Entities;
using TatumBank.Infrastructure.Database;

namespace TatumBank.Infrastructure.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly IDbSession _session;

        public AdminRepository(IDbSession session)
        {
            _session = session;
        }
        public Task AddAsync(Admin admin)
        {
            const string sql = """
                INSERT INTO Admins (Id, Email, PasswordHash, CreatedAt)
                VALUES (@Id, @Email, @PasswordHash, @CreatedAt)
                """;

            return _session.Connection.ExecuteAsync(sql, admin, _session.Transaction);
        }

        public Task<Admin> AnyAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Admin> GetByEmailAsync(string email)
        {
            const string sql = "SELECT * FROM Admins WHERE Email = @Email";
            return _session.Connection.QuerySingleOrDefaultAsync<Admin>(sql, new { Email = email }, _session.Transaction);
        }
    }
}
