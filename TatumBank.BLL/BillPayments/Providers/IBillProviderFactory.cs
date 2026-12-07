using TatumBank.Domain.Enums;

namespace TatumBank.BLL.BillPayments.Providers;

    public interface IBillProviderFactory
    {
        Task<IBillProvider> GetActiveProviderAsync();

        IBillProvider GetProvider(BillProvider provider);
    }
