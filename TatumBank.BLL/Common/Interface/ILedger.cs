using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.BLL.Accounts.DTOs;
using TatumBank.Domain.Enums;

namespace TatumBank.BLL.Common.Interface
{
    public interface ILedger
    {
       Task<AccountResponseDto> DebitAsync(
           Guid accountId,
           decimal amount,
           TransactionCategory category,
           string reference,
           string? description = null,
           Guid? transferId = null,
           Guid? billPaymentId = null
        );

        Task<AccountResponseDto> CreditAsync(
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
