
using TatumBank.Domain.Enums;
using Microsoft.Extensions.Caching.Hybrid;
using TatumBank.BLL.BillPayments.ProviderSelection.Interface;

namespace TatumBank.BLL.BillPayments.Providers;

public class BillProviderFactory : IBillProviderFactory
{
    private readonly IEnumerable<IBillProvider> _billProviders;

    private readonly HybridCache _cache;

    private readonly IProviderSettingsRepository _settingsRepository;

    public const string ActiveProviderKey = "ActiveProvider";

    public BillProviderFactory(IEnumerable<IBillProvider> billProviders, HybridCache cache, IProviderSettingsRepository settingsRepository)
    {
        _billProviders = billProviders;
        _cache = cache;
        _settingsRepository = settingsRepository;
    }

    public IBillProvider GetProvider(BillProvider provider)
    {
        var wantedProvider = _billProviders.FirstOrDefault(p => p.Provider == provider);

        if (wantedProvider == null)
        {
            throw new InvalidOperationException($"No adapter registered for {provider}");
        }

        return wantedProvider;
    }

    public async Task<IBillProvider> GetActiveProviderAsync()
    {
        var activeProviderSetting = await _cache.GetOrCreateAsync(ActiveProviderKey,async ct =>
        {
            var settings = await _settingsRepository.GetAsync();
            if (settings == null)
            {
                throw new InvalidOperationException("ProviderSettings row missing, run the setup script");
            }
            return settings.ActiveProvider;
        });
        return GetProvider(activeProviderSetting);
    }
}
