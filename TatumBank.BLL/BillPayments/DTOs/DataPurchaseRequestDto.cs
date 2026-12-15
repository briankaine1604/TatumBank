using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using TatumBank.Domain.Enums;

namespace TatumBank.BLL.BillPayments.DTOs
{
    public class DataPurchaseRequestDto
    {
        [Required, EnumDataType(typeof(Network))]
        public Network Network { get; set; }

        [Required]
        [RegularExpression(@"^0\d{10}$", ErrorMessage = "Phone number must start with 0 and be 11 digits long.")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public string DataPlanCode { get; set; } = string.Empty;

        public string ClientReference { get; set; } = string.Empty;
    }
}
