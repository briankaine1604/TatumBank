namespace TatumBank.BLL.BillPayments.Models
{
    public enum  BuyBillOutcome
    {
        Success = 1,

        InsufficientFunds = 2,

        AccountNotFound = 3,

        AccountFrozen = 4,

        InvalidDataPlan= 5,

        Pending = 6,

        Unknown = 7,

        Failed = 8,

        DuplicateReference = 9,

        PaymentNotFound = 10,
        InvalidBillType = 11,
        InvalidNetwork = 12,
    }
}
