namespace TatumBank.Domain.Enums;

public enum AccountStatus { Active = 1, Frozen = 2, Closed = 3 }

public enum TransactionType { Credit = 1, Debit = 2 }

public enum TransactionCategory
{
    Deposit = 1,
    Withdrawal = 2,
    Transfer = 3,
    BillPayment = 4,
    Refund = 5
}

public enum TransferStatus { Pending = 1, Completed = 2, Failed = 3 }

public enum BillType { Airtime = 1, Data = 2 }

public enum Network { Mtn = 1, Glo = 2, Airtel = 3, NineMobile = 4 }

public enum BillProvider { VTpass = 1, CoralPay = 2 }

public enum BillPaymentStatus
{
    Pending = 1,
    Unknown = 2,
    Success = 3,
    Failed = 4
}

public enum TransactionOutcome
{
    Success = 1,
    InvalidAmount = 2,
    AccountNotFound = 3,
    AccountInactive = 4,
    InsufficientFunds = 5
}
