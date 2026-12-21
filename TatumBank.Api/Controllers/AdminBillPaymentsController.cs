using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TatumBank.Api.Extensions;
using TatumBank.BLL.BillPayments.Interface;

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
            return result.ToActionResult();
        }

       
    }
}
