using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TatumBank.BLL.BillPayments.Interface;
using TatumBank.BLL.BillPayments.Models;

namespace TatumBank.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Admin")]
    [Route("api/admin/bill-payments")]
    public class AdminBillPaymentsController : ControllerBase
    {
        private readonly IPurchaseBillService _billPaymentService;

        public AdminBillPaymentsController(IPurchaseBillService billPaymentService)
        {
            _billPaymentService = billPaymentService;
        }

        [HttpPost("{requestId}/check-status")]
        public async Task<IActionResult> CheckStatus(string requestId)
        {
            var result = await _billPaymentService.CheckStatusAsync(requestId);

            return result.Outcome == BuyBillOutcome.PaymentNotFound
                ? NotFound(new { message = "Payment not found." })
                : Ok(result.Payment);
        }

       
    }
}
