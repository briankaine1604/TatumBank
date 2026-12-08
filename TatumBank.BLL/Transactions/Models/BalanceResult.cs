using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.BLL.Transactions.DTOs;
using TatumBank.Domain.Enums;

namespace TatumBank.BLL.Transactions.Models
{
    public class BalanceResult
    {
        public TransactionOutcome Outcome { get; set; }
        public BalanceResponseDto? Response { get; set; }
    }
}
