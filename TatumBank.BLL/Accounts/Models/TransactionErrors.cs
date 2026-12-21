using TatumBank.BLL.Common;

namespace TatumBank.BLL.Accounts.Models;

public static class TransactionErrors
{
    public static readonly Error AccountNotFound =
        new(ResultKind.NotFound, "AccountNotFound", "Account not found.");

    public static readonly Error TransactionNotFound =
        new(ResultKind.NotFound, "TransactionNotFound", "Transaction not found.");
}
