using System.ComponentModel.DataAnnotations;
using TatumBank.Domain.Enums;

namespace TatumBank.BLL.BillPayments.ProviderSelection.DTOs;
public class SwitchProviderRequestDto
{

    [Required]
    [EnumDataType(typeof(BillType))]
    public BillType BillType { get; set; }
    [Required]
    [EnumDataType(typeof(BillProvider))]
    public BillProvider Provider { get; set; }
}
