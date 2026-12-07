using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using TatumBank.BLL.Admins.DTOs;
using TatumBank.BLL.Admins.Interface;
using TatumBank.BLL.Auth.Interface;

namespace TatumBank.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminAuth : ControllerBase
    {
        private readonly IAdminAuthService _authService;
        public AdminAuth(IAdminAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> AdminLogin([FromBody] AdminLoginDtos request)
        {
            var response = await _authService.LoginAsync(request);

            if (response == null)
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }

            return Ok(response);
        }
    }
}
