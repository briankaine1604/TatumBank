using Dapper;
using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.BLL.Admins.Interface;
using TatumBank.Domain.Entities;
using TatumBank.Infrastructure.Database;

namespace TatumBank.Infrastructure.Repositories
{
    public class AccountStatusLogRepository : IAccountStatusLogRepository
    {
        private readonly IDbSession _session;
        public AccountStatusLogRepository(IDbSession session)
        {
            _session = session;
        }
        public async Task AddAsync(AccountStatusLog log)
        {
            const string query = @"
                INSERT INTO AccountStatusLog
                (Id, AccountId, AdminId, FromStatus, ToStatus, ChangedAt)
                VALUES (@Id, @AccountId, @AdminId, @FromStatus, @ToStatus, @ChangedAt)";
            await _session.Connection.ExecuteAsync(query, log, _session.Transaction);
        }
    }
}
