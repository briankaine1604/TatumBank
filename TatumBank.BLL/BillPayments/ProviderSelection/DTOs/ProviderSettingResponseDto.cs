

using TatumBank.Domain.Enums;

namespace TatumBank.BLL.BillPayments.ProviderSelection.DTOs;

public class ProviderSettingResponseDto
{
    public BillProvider ActiveProvider { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Guid? UpdatedByAdminId { get; set; }
}
