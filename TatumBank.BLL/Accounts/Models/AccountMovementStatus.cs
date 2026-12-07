using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.Domain.Entities;

namespace TatumBank.BLL.Accounts.Models
{
    public enum AccountMovementStatus
    {
        Succeeded,
        AccountNotFound,
        AccountNotActive,
        InsufficientFunds,
        DuplicateReference
    }

    public sealed record AccountMovementOutcome(
        AccountMovementStatus Status,
        Transaction? Transaction = null)
    {
        public bool IsSuccess => Status == AccountMovementStatus.Succeeded;

        public static AccountMovementOutcome Success(Transaction transaction) =>
            new(AccountMovementStatus.Succeeded, transaction);

        public static AccountMovementOutcome Fail(AccountMovementStatus status) =>
            new(status);
    }
}
