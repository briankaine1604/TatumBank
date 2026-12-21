using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TatumBank.BLL.Accounts.Interface;
using TatumBank.Api.Extensions;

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
            var result = await _historyService.GetByIdAsync(id);
            return result.ToActionResult();
        }

        [HttpGet("user/{userId:guid}")]
        public async Task<IActionResult> GetUserTransactions(
            Guid userId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _historyService.GetCustomerHistoryAsync(userId, page, pageSize);
            return result.ToActionResult();
        }
    }
}