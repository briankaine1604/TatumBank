using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TatumBank.Api.Extensions;
using TatumBank.BLL.Admins.Interface;
using TatumBank.BLL.Admins.Models;

namespace TatumBank.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Admin")]
    [Route("api/admin/accounts")]
    public class AdminAccountsController : ControllerBase
    {
        private readonly IAdminAccountService _accountService;

        public AdminAccountsController(IAdminAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAccounts([FromQuery] int page = 1)
        {
            var result = await _accountService.GetPagedAccountsAsync(page);
            return Ok(result);
        }

        [HttpGet("{accountNumber}")]
        public async Task<IActionResult> GetAccount(string accountNumber)
        {
            var account = await _accountService.GetAccountAsync(accountNumber);

            return account == null
                ? NotFound(new { message = "Account not found." })
                : Ok(account);
        }

        [HttpPut("{accountNumber}/freeze")]
        public async Task<IActionResult> Freeze(string accountNumber)
        {
            var adminId = User.GetAdminId();
            if (adminId is null) return Unauthorized();

            var result = await _accountService.FreezeAsync(accountNumber, adminId.Value);
            return ToResponse(result);
        }

        [HttpPut("{accountNumber}/unfreeze")]
        public async Task<IActionResult> Unfreeze(string accountNumber)
        {
            var adminId = User.GetAdminId();
            if (adminId is null) return Unauthorized();

            var result = await _accountService.UnfreezeAsync(accountNumber, adminId.Value);
            return ToResponse(result);
        }

        [HttpPut("{accountNumber}/close")]
        public async Task<IActionResult> Close(string accountNumber)
        {
            var adminId = User.GetAdminId();
            if (adminId is null) return Unauthorized();

            var result = await _accountService.CloseAsync(accountNumber, adminId.Value);
            return ToResponse(result);
        }

        // Turns the service's outcome into the right HTTP reply. Shared by freeze, unfreeze and close.
        private IActionResult ToResponse(AccountActionResult result) => result.Outcome switch
        {
            AccountActionOutcome.Success => Ok(result.Response),
            AccountActionOutcome.NotFound => NotFound(new { message = "Account not found." }),
            AccountActionOutcome.NotActive => Conflict(new { message = "Only active accounts can be frozen.", account = result.Response }),
            AccountActionOutcome.NotFrozen => Conflict(new { message = "This account is not frozen.", account = result.Response }),
            AccountActionOutcome.AlreadyClosed => Conflict(new { message = "This account is already closed.", account = result.Response }),
            AccountActionOutcome.BalanceNotZero => Conflict(new { message = "The balance must be zero before the account can be closed.", account = result.Response }),
            _ => StatusCode(500)
        };
    }
}