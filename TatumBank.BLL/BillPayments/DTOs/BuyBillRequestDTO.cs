//using System.ComponentModel.DataAnnotations;
//using TatumBank.Domain.Enums;

//namespace TatumBank.BLL.BillPayments.DTOs;

//public class PurchaseBillRequestDto
//{
//    [Required, EnumDataType(typeof(BillType))]
//    public BillType BillType { get; set; }

//    [Required, EnumDataType(typeof(Network))]
//    public Network Network { get; set; }

//    [Required]
//    [RegularExpression(@"^0\d{10}$", ErrorMessage = "Phone number must be 11 digits starting with 0, e.g. 08012345678.")]
//    public string PhoneNumber { get; set; } = string.Empty;

//    [Range(0.01, 1000000)]
//    public decimal Amount { get; set; }

//    [MaxLength(50)]
//    public string? DataPlanCode { get; set; }

//    [Required, MaxLength(40)]
//    public string ClientReference { get; set; } = string.Empty;
//}