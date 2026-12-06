using TatumBank.BLL.Accounts.DTOs;

namespace TatumBank.BLL.Auth.DTOs;

public class RegisterResponseDto
{
    public CustomerResponseDto Customer { get; set; } = null!;
    public AccountResponseDto Account { get; set; } = null!;
}