using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TatumBank.BLL.Transactions.DTOs
{
    public class TransactionRequestDto
    {
        [Range(1, 100000000)]
        public decimal Amount { get; set; }

        [MaxLength(255)]
        public string? Description { get; set; }
    }
}
