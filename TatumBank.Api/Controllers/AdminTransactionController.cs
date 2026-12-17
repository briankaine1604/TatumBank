using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TatumBank.BLL.Accounts.Interface;

namespace TatumBank.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Admin")]
    [Route("api/admin/transactions")]
    public class AdminTransactionsController : ControllerBase
    {
        private readonly ITransactionHistoryService _historyService;

        public AdminTransactionsController(ITransactionHistoryService historyService)
        {
            _historyService = historyService;
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetTransaction(Guid id)
        {
            var transaction = await _historyService.GetByIdAsync(id);

            return transaction == null
                ? NotFound(new { message = "Transaction not found." })
                : Ok(transaction);
        }

        [HttpGet("user/{userId:guid}")]
        public async Task<IActionResult> GetUserTransactions(
            Guid userId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _historyService.GetCustomerHistoryAsync(userId, page, pageSize);
            return Ok(result);
        }
    }
}