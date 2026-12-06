using TatumBank.Domain.Enums;

namespace TatumBank.BLL.BillPayments.DTOs;

public class BillPaymentResponseDto
{
    public Guid Id { get; set; }
    public BillType BillType { get; set; }
    public Network Network { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public BillPaymentStatus Status { get; set; }
    public string ClientReference { get; set; } = string.Empty;
    public string? Message { get; set; }
    public DateTime CreatedAt { get; set; }
}