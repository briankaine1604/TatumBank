using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TatumBank.Api.Extensions;
using TatumBank.BLL.BillPayments.ProviderSelection.DTOs;
using TatumBank.BLL.BillPayments.ProviderSelection.Interface;
using TatumBank.BLL.BillPayments.ProviderSelection.Models;
using TatumBank.Domain.Enums;

namespace TatumBank.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Admin")]
    [Route("api/admin/bill-provider")]
    public class AdminProvidersController : ControllerBase
    {
        private readonly IProviderSettingsService _providerSettingsService;
        public AdminProvidersController (IProviderSettingsService providerSettingsService)
        {
            _providerSettingsService = providerSettingsService;
        }
        [HttpGet]
        public async Task<IActionResult> GetCurrent([FromQuery] BillType? billType)
        {
            if (billType is null || !Enum.IsDefined(billType.Value))
                return BadRequest(new { message = "Please choose a bill type: 1 = Airtime, 2 = Data." });

            var settings = await _providerSettingsService.GetCurrentProviderAsync(billType.Value);

            if (settings == null)
                return StatusCode(500, new { message = "Provider settings are not set up." });

            return Ok(settings);
        }

        [HttpPut]
        public async Task<IActionResult> SwitchProvider(SwitchProviderRequestDto request)
        {
            var adminId = User.GetAdminId();
            if (adminId is null) return Unauthorized();

            var result = await _providerSettingsService.SwitchAsync(request, adminId.Value);

            return result.Outcome switch
            {
                SwitchProviderOutcome.Success => Ok(result.Response),
                SwitchProviderOutcome.AlreadyActive => Conflict(result.Response),
                SwitchProviderOutcome.ChangedByAnotherAdmin => Conflict(new
                {
                    message = "Another admin changed this setting. Here is the current provider.",
                    current = result.Response
                }),
                SwitchProviderOutcome.InvalidProvider => BadRequest(new { message = "That provider doesn't exist." }),
                SwitchProviderOutcome.InvalidBillType => BadRequest(new { message = "That bill type doesn't exist." }),
                SwitchProviderOutcome.SettingsMissing => StatusCode(500, new { message = "Provider settings are not set up." }),
                _ => StatusCode(500)
            };
        }
    }
}
