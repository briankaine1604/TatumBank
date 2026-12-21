using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TatumBank.Api.Extensions;
using System.Security.Claims;
using TatumBank.BLL.Transfers;
using TatumBank.BLL.Transfers.Models;
using TatumBank.BLL.Transfers.Service;

namespace TatumBank.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TransfersController : ControllerBase
    {
        private readonly ITransferService _transferService;
        
        public TransfersController(ITransferService transferService)
        {
            _transferService = transferService;
        }

        [HttpPost]
        public async Task<IActionResult> Transfer([FromBody] TransferRequestDto request)
        {
            var value = User.FindFirstValue("Sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(value, out var customerId))
                return Unauthorized();

            var result = await _transferService.TransferAsync(customerId, request);
            return result.ToActionResult();

        }
    }
}
