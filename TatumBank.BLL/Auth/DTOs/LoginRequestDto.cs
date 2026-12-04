namespace TatumBank.BLL.Auth.DTOs
{
    public class LoginRequestDto
    {
        public required string Email { get; set; }
        public required string PasswordHash { get; set; }
    }
}
