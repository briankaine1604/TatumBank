using System.ComponentModel.DataAnnotations;
using TatumBank.Domain.Enums;

namespace TatumBank.BLL.BillPayments.DTOs;

public class PurchaseBillRequestDto
{
    [Required]
    public BillType BillType { get; set; }

    [Required]
    public Network Network { get; set; }

    [Required, MaxLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Range(0.01, 1000000)]
    public decimal Amount { get; set; }

    [MaxLength(50)]
    public string? DataPlanCode { get; set; }

    [Required, MaxLength(40)]
    public string ClientReference { get; set; } = string.Empty;
}