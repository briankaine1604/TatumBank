using Dapper;
using TatumBank.BLL.BillPayments.ProviderSelection.Interface;
using TatumBank.Domain.Entities;
using TatumBank.Infrastructure.Database;

namespace TatumBank.Infrastructure.Repositories;

public class ProviderSwitchLogRepository : IProviderSwitchLogRepository
{
    private readonly IDbSession _session;

    public ProviderSwitchLogRepository(IDbSession session)
    {
        _session = session;
    }

    public async Task AddAsync(ProviderSwitchLog log)
    {
        const string query = @"
            INSERT INTO ProviderSwitchLog
            (
                Id,
                AdminId,
                BillType,
                FromProvider,
                ToProvider,
                SwitchedAt
            )
            VALUES
            (
                @Id,
                @AdminId,
                @BillType,
                @FromProvider,
                @ToProvider,
                @SwitchedAt
            )";

        await _session.Connection.ExecuteAsync(
            query,
            log,
            _session.Transaction);
    }
}