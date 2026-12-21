using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TatumBank.BLL.Accounts.Interface;
using TatumBank.Api.Extensions;

namespace TatumBank.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TransactionHistoryController : ControllerBase
    {
        private readonly ITransactionHistoryService _historyService;

        public TransactionHistoryController(ITransactionHistoryService historyService)
        {
            _historyService = historyService;
        }

        [HttpGet]
        public async Task<IActionResult> GetMyHistory([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var value = User.FindFirstValue("Sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(value, out var customerId))
                return Unauthorized();

            var result = await _historyService.GetCustomerHistoryAsync(customerId, page, pageSize);
            return result.ToActionResult();
        }
    }
}