using TatumBank.Domain.Entities;
using TatumBank.Domain.Enums;

namespace TatumBank.BLL.BillPayments.ProviderSelection.Interface;
public interface IProviderSettingsRepository
{
    Task<ProviderSettings?> GetAsync(BillType billType);
    //changes the provider only if it is still the expected one; returns false if nothing was changed.
    Task<bool> UpdateActiveProviderAsync(BillType billType, BillProvider newProvider, BillProvider currentProvider);
}
