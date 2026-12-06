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

       
    }
}
