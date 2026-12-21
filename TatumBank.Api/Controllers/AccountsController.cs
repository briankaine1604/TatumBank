using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TatumBank.Api.Extensions;
using TatumBank.BLL.Common;
using TatumBank.BLL.Transactions.DTOs;
using TatumBank.BLL.Transactions.Models;
using TatumBank.BLL.Transactions.Service;
using TatumBank.Domain.Enums;

namespace TatumBank.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AccountsController : ControllerBase
    {
        private readonly ITransactionService _transactionService;

        public AccountsController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        [HttpPost("deposit")]
        public async Task<IActionResult> Deposit([FromBody] TransactionRequestDto request)
        {
            var value = User.FindFirstValue("Sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(value, out var customerId))
                return Unauthorized();
            var result = await _transactionService.DepositAsync(customerId, request);

            return result.ToActionResult();
        }

        [HttpPost("withdraw")]
        public async Task<IActionResult> Withdraw([FromBody] TransactionRequestDto request)
        {
            var value = User.FindFirstValue("Sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(value, out var customerId))
                return Unauthorized();

            var result = await _transactionService.WithdrawAsync(customerId, request);

            return result.ToActionResult();
        }

        [HttpGet("balance")]
        public async Task<IActionResult> GetBalance()
        {
            var value = User.FindFirstValue("Sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(value, out var customerId))
                return Unauthorized();
            var result = await _transactionService.GetBalanceAsync(customerId);
            return result.ToActionResult();
        }

        [HttpGet("Me")]
        public async Task<IActionResult> MyAccount ()
        {
            var value = User.FindFirstValue("Sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(!Guid.TryParse(value, out var customerId))
            {
                return NotFound(new { message = "Invalid customer ID." });
            }

            var result = await _transactionService.MyAcountAsync(customerId);
            return result.ToActionResult();
        }

    }
}
