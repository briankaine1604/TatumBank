using TatumBank.Domain.Enums;

namespace TatumBank.BLL.BillPayments.Providers;

    public interface IBillProviderFactory
    {
        Task<IBillProvider> GetActiveProviderAsync(BillType billType);

        IBillProvider GetProvider(BillProvider provider);
    }
