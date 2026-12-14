
using Dapper;
using TatumBank.BLL.BillPayments.ProviderSelection.Interface;
using TatumBank.Domain.Entities;
using TatumBank.Infrastructure.Database;
using TatumBank.Domain.Enums;

namespace TatumBank.Infrastructure.Repositories;

public class ProviderSettingsRepository : IProviderSettingsRepository
{
    private readonly IDbSession _session;

    public ProviderSettingsRepository(IDbSession session)
    {
        _session = session;
    }

    public async Task<ProviderSettings?> GetAsync(BillType billType)
    {
        const string query = @"
            SELECT BillType, ActiveProvider
            FROM ProviderSettings
            WHERE BillType = @BillType";

        return await _session.Connection.QuerySingleOrDefaultAsync<ProviderSettings>(
            query,
            new { BillType = billType },
            _session.Transaction);
    }

    public async Task<bool> UpdateActiveProviderAsync(
        BillType billType,
        BillProvider newProvider,
        BillProvider currentProvider)
    {
        const string query = @"
            UPDATE ProviderSettings
            SET ActiveProvider = @NewProvider
            WHERE BillType = @BillType
              AND ActiveProvider = @CurrentProvider";

        var rows = await _session.Connection.ExecuteAsync(
            query,
            new
            {
                BillType = billType,
                NewProvider = newProvider,
                CurrentProvider = currentProvider
            },
            _session.Transaction);

        return rows == 1;
    }
}
