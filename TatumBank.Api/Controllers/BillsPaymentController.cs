using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using TatumBank.Api.Extensions;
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
            var customerId = User.GetCustomerId();
            if (customerId is null) return Unauthorized();
            var result = await _billPaymentService.AirtimePurchaseAsync(customerId.Value, request);
            return result.ToActionResult();

        }

        [HttpPost("purchase/data")]
        public async Task<IActionResult> PurchaseData([FromBody] DataPurchaseRequestDto request)
        {
            var customerId = User.GetCustomerId();
            if (customerId is null) return Unauthorized();
            var result = await _billPaymentService.DataPurchaseAsync(customerId.Value, request);
            return result.ToActionResult();

        }
        [HttpGet("data-plans")]
        public async Task<IActionResult> GetDataPlans([FromQuery] Network network)
        {
            var result = await _billPaymentService.GetDataPlansAsync(network);
            return result.ToActionResult();
        }

    }
}