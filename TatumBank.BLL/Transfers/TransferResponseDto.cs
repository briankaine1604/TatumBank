using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.Domain.Enums;

namespace TatumBank.BLL.Transfers
{
    public class TransferResponseDto
    {
        public string reference { get; set; } = string.Empty;
        public string SenderAccountNumber { get; set; } = string.Empty;
        public string RecipientAccountNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public TransferStatus Status { get; set; } = TransferStatus.Pending;
        public string description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
