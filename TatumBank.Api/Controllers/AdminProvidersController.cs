using Microsoft.AspNetCore.Mvc;
using TatumBank.BLL.BillPayments.ProviderSelection.DTOs;
using TatumBank.BLL.BillPayments.ProviderSelection.Interface;
using TatumBank.BLL.BillPayments.ProviderSelection.Models;

namespace TatumBank.Api.Controllers
{
    [ApiController]
    [Route("api/admin/bill-provider")]
    public class AdminProvidersController : ControllerBase
    {
        private readonly IProviderSettingsService _providerSettingsService;
        public AdminProvidersController (IProviderSettingsService providerSettingsService)
        {
            _providerSettingsService = providerSettingsService;
        }

        [HttpGet]
        public async Task<IActionResult> GetCurrent()
        {
            var settings = await _providerSettingsService.GetCurrentProviderAsync();
            if (settings == null)
            {
                return StatusCode(500, new { message = "Provider settings are not set up." });
            }
            return Ok(settings);
        }

        [HttpPut]
        public async Task<IActionResult> SwitchProvider(SwitchProviderRequestDto request)
        {
            //replace with User.GetAdminId when login is ready
            var adminId = Guid.Parse("13F1AA72-4D11-49C8-8155-EC6EC06544A2");
            var result = await _providerSettingsService.SwitchAsync(request, adminId);
            return result.Outcome switch
            {
                SwitchProviderOutcome.Success => Ok(result.Response),
                SwitchProviderOutcome.AlreadyActive => Conflict(result.Response),
                SwitchProviderOutcome.InvalidProvider => BadRequest(new { message = "That provider doesn't exist." }),
                SwitchProviderOutcome.SettingsMissing => StatusCode(500, new { message = "Provider settings are not set up." }),
                _ => StatusCode(500)
            };
        }
    }
}
