using TatumBank.BLL.Common;

namespace TatumBank.BLL.BillPayments.Models;

public static class BillErrors
{
    public static readonly Error AccountNotFound = new(ResultKind.NotFound, "AccountNotFound", "Your account was not found.");
    public static readonly Error AccountFrozen = new(ResultKind.Forbidden, "AccountFrozen", "Your account is frozen.");
    public static readonly Error InsufficientFunds = new(ResultKind.Unprocessable, "InsufficientFunds", "Insufficient funds.");
    public static readonly Error InvalidDataPlan = new(ResultKind.Validation, "InvalidDataPlan", "Invalid data plan code.");
    public static readonly Error InvalidNetwork = new(ResultKind.Validation, "InvalidNetwork", "Invalid network selected.");
    public static readonly Error DuplicateReference = new(ResultKind.Conflict, "DuplicateReference", "Duplicate reference detected.");
    public static readonly Error PaymentNotFound = new(ResultKind.NotFound, "PaymentNotFound", "Payment not found.");
    public static readonly Error PaymentFailed = new(ResultKind.Unprocessable, "PaymentFailed", "Payment failed.");
    public static readonly Error Unknown = new(ResultKind.Failure, "Unknown", "An unknown error occurred.");
}
