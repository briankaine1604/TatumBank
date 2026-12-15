using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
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

            return ToResponse(result);
        }

        [HttpPost("withdraw")]
        public async Task<IActionResult> Withdraw([FromBody] TransactionRequestDto request)
        {
            var value = User.FindFirstValue("Sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(value, out var customerId))
                return Unauthorized();

            var result = await _transactionService.WithdrawAsync(customerId, request);

            return ToResponse(result);
        }

        [HttpGet("balance")]
        public async Task<IActionResult> GetBalance()
        {
            var value = User.FindFirstValue("Sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(value, out var customerId))
                return Unauthorized();
            var result = await _transactionService.GetBalanceAsync(customerId);
            return result.Outcome switch
            {
                TransactionOutcome.Success => Ok(result.Response),
                TransactionOutcome.AccountNotFound => NotFound(new { message = "Your account was not found." }),
                _ => StatusCode(500)
            };
        }

        [HttpGet("Me")]
        public async Task<IActionResult> MyAccount ()
        {
            var value = User.FindFirstValue("Sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(!Guid.TryParse(value, out var customerId))
            {
                return NotFound(new { message = "Invalid customer ID." });
            }

            var account = await _transactionService.MyAcountAsync(customerId);
            return Ok(new
            {
                AccountNumber = account.AccountNumber,
                Balance = account.Balance,
                Status = account.Status,
                CreatedAt = TimeHelper.ToLagos(account.CreatedAt)
            });
        }



        private IActionResult ToResponse(TransactionResult result) => result.Outcome switch
        {
            TransactionOutcome.Success => StatusCode(201, result.Response),
            TransactionOutcome.InvalidAmount => BadRequest(new { message = "Invalid amount." }),
            TransactionOutcome.AccountNotFound => NotFound(new { message = "Your account was not found." }),
            TransactionOutcome.AccountInactive => StatusCode(403, new { message = "Your account cannot do this right now." }),
            TransactionOutcome.InsufficientFunds => UnprocessableEntity(new { message = "Insufficient funds." }),
            _ => StatusCode(500)
        };
    }
}
