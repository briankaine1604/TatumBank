using TatumBank.BLL.BillPayments.ProviderSelection.DTOs;
using TatumBank.BLL.BillPayments.ProviderSelection.Models;
using TatumBank.Domain.Enums;
namespace TatumBank.BLL.BillPayments.ProviderSelection.Interface
{
    public interface IProviderSettingsService
    {
        Task<ProviderSettingResponseDto?> GetCurrentProviderAsync(BillType billType);
        Task<SwitchProviderResult> SwitchAsync(SwitchProviderRequestDto request, Guid adminId);

        Task<BillProvider> GetActiveProviderAsync(BillType billType);
    }
}
