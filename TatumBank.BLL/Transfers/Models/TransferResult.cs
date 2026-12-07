using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.BLL.Transfers.DTOs;

namespace TatumBank.BLL.Transfers.Models
{
    public class TransferResult
    {
        public TransferOutcome Outcome { get; set; }
        public TransferResponseDto? Response { get; set; }
    }
}
