using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TatumBank.BLL.Accounts.DTOs;
using TatumBank.BLL.Accounts.Interface;

namespace TatumBank.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TransactionHistoryController : Controller
    {
        private readonly ITransactionHistoryService _history;

        public TransactionHistoryController(ITransactionHistoryService history) => _history = history;
        [HttpGet("/{accountId:guid}/transactions")]
        public async Task<ActionResult<IReadOnlyList<TransactionResponseDto>>> GetAccountHistory(
            Guid accountId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(idClaim, out var customerId))
                return Unauthorized();

            var result = await _history.GetAccountHistoryAsync(
                accountId, customerId, User.IsInRole("Admin"), page, pageSize);

            return result is null ? NotFound() : Ok(result);
        }

        [HttpGet("api/transactions/{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<TransactionResponseDto>> GetById(Guid id)
        {
            var result = await _history.GetByIdAsync(id);
            return result is null ? NotFound() : Ok(result);
        }

        [HttpGet("api/users/{userId:guid}/transactions")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IReadOnlyList<TransactionResponseDto>>> GetByUser(
        Guid userId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _history.GetCustomerHistoryAsync(userId, page, pageSize);
            return Ok(result);
        }
    }
}
