using System;
using System.Collections.Generic;
using System.Text;

namespace TatumBank.BLL.Transfers.Models
{
    public enum TransferOutcome
    {
        Success = 1,
        SenderAccountNotFound = 2,
        ReceiverAccountNotFound = 3,
        SameAccount = 4,
        SenderAccountInactive = 5,
        ReceiverAccountInactive = 6,
        InsufficientFunds = 7,
        DuplicateReference = 8,
        InvalidAmount = 9
    }
}
