
using TatumBank.Domain.Entities;

namespace TatumBank.BLL.BillPayments.ProviderSelection.Interface;
public interface IProviderSwitchLogRepository
{
    Task AddAsync(ProviderSwitchLog log);
}
