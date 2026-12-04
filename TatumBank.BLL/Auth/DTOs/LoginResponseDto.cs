namespace TatumBank.BLL.Auth.DTOs;

public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public RegisterCustomerResponseDto Customer { get; set; } = null!;
}


