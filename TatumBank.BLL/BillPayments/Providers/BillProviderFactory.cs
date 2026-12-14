
using Microsoft.Extensions.DependencyInjection;
using TatumBank.BLL.BillPayments.ProviderSelection.Interface;
using TatumBank.Domain.Enums;

namespace TatumBank.BLL.BillPayments.Providers;

public class BillProviderFactory : IBillProviderFactory
{
    private readonly IServiceProvider _sp;
    private readonly IProviderSettingsService _settings;

    public BillProviderFactory(
        IServiceProvider sp,
        IProviderSettingsService settings)
    {
        _sp = sp;
        _settings = settings;
    }

    public IBillProvider GetProvider(BillProvider provider)
        => _sp.GetRequiredKeyedService<IBillProvider>(provider);

    public async Task<IBillProvider> GetActiveProviderAsync(BillType billType)
        => GetProvider(await _settings.GetActiveProviderAsync(billType));
}
