using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using TatumBank.BLL.BillPayments.DTOs;
using TatumBank.BLL.BillPayments.Interface;
using TatumBank.BLL.BillPayments.Models;
using TatumBank.Domain.Enums;


namespace TatumBank.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BillsPaymentController : ControllerBase
    {
        private readonly IPurchaseBillService _billPaymentService;
        public BillsPaymentController(IPurchaseBillService billPaymentService)
        {
            _billPaymentService = billPaymentService;
        }
        [HttpPost("purchase/airtime")]
        public async Task<IActionResult> PurchaseAirtime([FromBody] AirtimePurchaseRequestDto request)
        {
            var value = User.FindFirstValue("Sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(value, out var customerId))
                return Unauthorized();
            var result = await _billPaymentService.AirtimePurchaseAsync(customerId, request);
            return result.Outcome switch
            {
                BuyBillOutcome.Success => Ok(result.Payment),
                BuyBillOutcome.Pending => Accepted(result.Payment),
                BuyBillOutcome.Unknown => Accepted(result.Payment),
                BuyBillOutcome.Failed => UnprocessableEntity(result.Payment),
                BuyBillOutcome.InsufficientFunds => BadRequest(new { message = "Insufficient funds." }),
                BuyBillOutcome.AccountNotFound => NotFound(new { message = "Your account was not found." }),
                BuyBillOutcome.AccountFrozen => BadRequest(new { message = "Your account is frozen." }),
                BuyBillOutcome.InvalidDataPlan => BadRequest(new { message = "Invalid data plan code." }),
                BuyBillOutcome.InvalidBillType => BadRequest(new { message = "Invalid bill type selected." }),
                BuyBillOutcome.InvalidNetwork => BadRequest(new { message = "Invalid network selected." }),
                BuyBillOutcome.DuplicateReference => Conflict(new { message = "Duplicate reference detected." }),
                BuyBillOutcome.PaymentNotFound => NotFound(new { message = "Payment not found." }),
                _ => StatusCode(500, new { message = "An unknown error occurred." })
            };
        }

        [HttpPost("purchase/data")]
        public async Task<IActionResult> PurchaseData([FromBody] DataPurchaseRequestDto request)
        {
            var value = User.FindFirstValue("Sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(value, out var customerId))
                return Unauthorized();

            var result = await _billPaymentService.DataPurchaseAsync(customerId, request);
            return result.Outcome switch
            {
                BuyBillOutcome.Success => Ok(result.Payment),
                BuyBillOutcome.Pending => Accepted(result.Payment),
                BuyBillOutcome.Unknown => Accepted(result.Payment),
                BuyBillOutcome.Failed => UnprocessableEntity(result.Payment),
                BuyBillOutcome.InsufficientFunds => BadRequest(new { message = "Insufficient funds." }),
                BuyBillOutcome.AccountNotFound => NotFound(new { message = "Your account was not found." }),
                BuyBillOutcome.AccountFrozen => BadRequest(new { message = "Your account is frozen." }),
                BuyBillOutcome.InvalidDataPlan => BadRequest(new { message = "Invalid data plan code." }),
                BuyBillOutcome.InvalidBillType => BadRequest(new { message = "Invalid bill type selected." }),
                BuyBillOutcome.InvalidNetwork => BadRequest(new { message = "Invalid network selected." }),
                BuyBillOutcome.DuplicateReference => Conflict(new { message = "Duplicate reference detected." }),
                BuyBillOutcome.PaymentNotFound => NotFound(new { message = "Payment not found." }),
                _ => StatusCode(500, new { message = "An unknown error occurred." })
            };
        }
        [HttpGet("data-plans")]
        public async Task<IActionResult> GetDataPlans([FromQuery] Network? network)
        {
            if (network is null || !Enum.IsDefined(network.Value))
                return BadRequest(new { message = "Data plan list not available. Please select a network." });

            var plans = await _billPaymentService.GetDataPlansAsync(network.Value);
            return Ok(plans);
        }

    }
}