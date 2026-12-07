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

    public async Task<ProviderSettings?> GetAsync()
    {
        const string query = "SELECT Id, ActiveProvider, UpdatedByAdminId, UpdatedAt FROM ProviderSettings WHERE Id = 1";
        return await _session.Connection.QuerySingleOrDefaultAsync<ProviderSettings>(query, null, _session.Transaction);
    }

    public async Task<bool> UpdateActiveProviderAsync(BillProvider newProvider, BillProvider currentProvider, Guid adminId)
    {
        const string query = @"
            UPDATE ProviderSettings 
            SET ActiveProvider = @NewProvider,
            UpdatedByAdminId = @AdminId,
            UpdatedAt = SYSUTCDATETIME()
            WHERE Id = 1 AND ActiveProvider = @CurrentProvider";
        var rows = await _session.Connection.ExecuteAsync(query, new { NewProvider = newProvider, CurrentProvider = currentProvider, AdminId = adminId }, _session.Transaction);
        return rows == 1;
    }
}
