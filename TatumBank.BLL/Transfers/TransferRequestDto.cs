using System;
using System.Collections.Generic;
using System.Text;

namespace TatumBank.BLL.Transfers
{
    public class TransferRequestDto
    {
        public decimal Amount { get; set; }
        public required string receiverAccount { get; set; }
    }
}
