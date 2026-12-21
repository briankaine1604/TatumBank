using TatumBank.BLL.Common;

namespace TatumBank.BLL.Transfers.Models;

public static class TransferErrors
{
    public static readonly Error SenderAccountNotFound =
        new(ResultKind.NotFound, "SenderAccountNotFound", "Your account was not found.");

    public static readonly Error ReceiverAccountNotFound =
        new(ResultKind.NotFound, "ReceiverAccountNotFound", "Receiver account was not found.");

    public static readonly Error SameAccount =
        new(ResultKind.Validation, "SameAccount", "You cannot transfer to your own account.");

    public static readonly Error SenderAccountInactive =
        new(ResultKind.Forbidden, "SenderAccountInactive", "Your account is not active.");

    public static readonly Error ReceiverAccountInactive =
        new(ResultKind.Unprocessable, "ReceiverAccountInactive", "Receiver account is closed.");

    public static readonly Error InsufficientFunds =
        new(ResultKind.Unprocessable, "InsufficientFunds", "Insufficient funds.");

    public static readonly Error DuplicateReference =
        new(ResultKind.Conflict, "DuplicateReference", "Possible Duplicate transfer.");

    public static readonly Error InvalidAmount =
        new(ResultKind.Validation, "InvalidAmount", "Invalid amount.");
}
