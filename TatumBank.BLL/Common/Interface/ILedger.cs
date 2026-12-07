using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.BLL.Accounts.DTOs;
using TatumBank.BLL.Accounts.Models;
using TatumBank.Domain.Enums;

namespace TatumBank.BLL.Common.Interface
{
    public interface ILedger
    {
       Task<AccountMovementOutcome> DebitAsync(
           Guid accountId,
           decimal amount,
           TransactionCategory category,
           string reference,
           string? description = null,
           Guid? transferId = null,
           Guid? billPaymentId = null
        );

        Task<AccountMovementOutcome> CreditAsync(
            Guid accountId,
            decimal amount,
            TransactionCategory category,
            string reference,
            string? description = null,
            Guid? transferId = null,
            Guid? billPaymentId = null
         );
    }
}
