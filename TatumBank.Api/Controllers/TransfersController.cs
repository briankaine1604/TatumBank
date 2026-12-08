using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

            return result.Outcome switch
            {
                TransferOutcome.Success => StatusCode(201, result.Response),
                TransferOutcome.SenderAccountNotFound => NotFound(new { message = "Your account was not found." }),
                TransferOutcome.ReceiverAccountNotFound => NotFound(new { message = "Receiver account was not found." }),
                TransferOutcome.SameAccount => BadRequest(new { message = "You cannot transfer to your own account." }),
                TransferOutcome.SenderAccountInactive => StatusCode(403, new { message = "Your account is not active." }),
                TransferOutcome.ReceiverAccountInactive => UnprocessableEntity(new { message = "Receiver account is closed." }),
                TransferOutcome.InsufficientFunds => UnprocessableEntity(new { message = "Insufficient funds." }),
                TransferOutcome.DuplicateReference => Conflict(new { message = "Possible Duplicate transfer." }),
                TransferOutcome.InvalidAmount => BadRequest(new { message = "Invalid amount." }),
                _ => StatusCode(500)

            };

        }
    }
}
