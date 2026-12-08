using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.Domain.Enums;

namespace TatumBank.BLL.Transactions.DTOs
{
    public class BalanceResponseDto
    {
        public string AccountNumber { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public AccountStatus Status { get; set; }
    }
}
