namespace TatumBank.BLL.Accounts.DTOs;

public class AccountResponseDto
{
    public string AccountNumber { get; set; } = string.Empty;
    public decimal Balance { get; set; }
}