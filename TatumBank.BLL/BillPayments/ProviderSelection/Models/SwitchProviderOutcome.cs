namespace TatumBank.BLL.BillPayments.ProviderSelection.Models;

public enum SwitchProviderOutcome
{
    Success = 1,
    InvalidProvider = 2,
    AlreadyActive = 3,
    SettingsMissing = 4,
    InvalidBillType = 5,
    ChangedByAnotherAdmin = 6
}
