

using TatumBank.Domain.Enums;

namespace TatumBank.BLL.BillPayments.ProviderSelection.DTOs;

public class ProviderSettingResponseDto
{
    public BillType BillType { get; set; }
    public BillProvider ActiveProvider { get; set; }
    
}
