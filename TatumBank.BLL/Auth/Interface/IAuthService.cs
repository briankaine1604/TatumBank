using TatumBank.BLL.Auth.DTOs;
using TatumBank.BLL.Auth.Models;

namespace TatumBank.BLL.Auth.Interface;

public interface IAuthService
{
    Task<LoginResult> LoginAsync(LoginRequestDto request);
    Task<RegisterResult> RegisterAsync(RegisterCustomerRequestDto request);
}