namespace TatumBank.BLL.Auth.Models;

public enum LoginOutcome
{
    Success = 1,
    InvalidCredentials = 2,
    AccountLocked = 3
}