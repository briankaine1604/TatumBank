using TatumBank.BLL.Common;

namespace TatumBank.BLL.Transactions.Models;

public static class TransactionErrors
{
    public static readonly Error AccountNotFound =
        new(ResultKind.NotFound, "AccountNotFound", "Your account was not found.");

    public static readonly Error InvalidAmount =
        new(ResultKind.Validation, "InvalidAmount", "Invalid amount.");

    public static readonly Error AccountInactive =
        new(ResultKind.Forbidden, "AccountInactive", "Your account cannot do this right now.");

    public static readonly Error InsufficientFunds =
        new(ResultKind.Unprocessable, "InsufficientFunds", "Insufficient funds.");
}
