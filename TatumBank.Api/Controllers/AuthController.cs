using Microsoft.AspNetCore.Mvc;
using TatumBank.BLL.Auth.DTOs;
using TatumBank.BLL.Auth.Interface;
using TatumBank.BLL.Auth.Models;

namespace TatumBank.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {

        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterCustomerRequestDto request)
        {
            var result = await _authService.RegisterAsync(request);

            return result.Outcome switch
            {
                RegisterOutcome.Success => StatusCode(201,result.Response),
                RegisterOutcome.EmailTaken => Conflict(new {message="Email Already registered"}),
                _=> StatusCode(500)

            };
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login (LoginRequestDto request)
        {
            var email = request.Email;
            var password = request.Password;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return BadRequest(new { message = "Email and password are required." });
            };

            var result = await _authService.LoginAsync(request);

            return result.Outcome switch
            {
                LoginOutcome.Success => Ok(result.Response),
                LoginOutcome.InvalidCredentials => Unauthorized(new { message = "Invalid email or password." }),
                LoginOutcome.AccountLocked => Unauthorized(new { message = $"Account is locked until {result.LockedUntil}." }),
                _ => StatusCode(500)
            };
        }

       
    }
}
