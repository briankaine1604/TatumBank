using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using TatumBank.Domain.Enums;

namespace TatumBank.BLL.BillPayments.DTOs
{
    public class AirtimePurchaseRequestDto
    {
        [Required, EnumDataType(typeof(Network))]
        public Network Network { get; set; }

        [Required]
        [RegularExpression(@"^0\d{10}$", ErrorMessage = "Phone number must start with 0 and be 11 digits long.")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Range(50, 1000000, ErrorMessage = "Airtime amount must be between ₦50 and ₦1,000,000.")]
        public decimal Amount { get; set; }

        [Required]
        public string ClientReference { get; set; } = string.Empty;
    }
}
