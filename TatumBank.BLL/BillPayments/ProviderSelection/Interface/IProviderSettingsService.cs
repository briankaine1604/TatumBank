using TatumBank.BLL.BillPayments.ProviderSelection.DTOs;
using TatumBank.BLL.BillPayments.ProviderSelection.Models;
namespace TatumBank.BLL.BillPayments.ProviderSelection.Interface
{
    public interface IProviderSettingsService
    {
        Task<ProviderSettingResponseDto?> GetCurrentProviderAsync();
        Task<SwitchProviderResult> SwitchAsync(SwitchProviderRequestDto request, Guid adminId);
    }
}
