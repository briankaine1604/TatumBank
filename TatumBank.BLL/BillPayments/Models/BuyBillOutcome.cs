namespace TatumBank.BLL.BillPayments.Models
{
    public enum  BuyBillOutcome
    {
        Success = 1,

        InsufficientFunds = 2,

        AccountNotFound = 3,

        AccountFrozen = 4,

        InvalidDataPlan= 5
    }
}
