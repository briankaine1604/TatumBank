using TatumBank.BLL.BillPayments.DTOs;

namespace TatumBank.BLL.BillPayments.Models;

public class PurchaseBillResult
{
    public BuyBillOutcome Outcome { get; set; }
    public BillPaymentResponseDto? Payment { get; set; }  // set when a payment row exists
}