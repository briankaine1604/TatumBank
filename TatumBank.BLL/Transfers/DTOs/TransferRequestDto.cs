using System.ComponentModel.DataAnnotations;

namespace TatumBank.BLL.Transfers;

public class TransferRequestDto
{
    [Range(50, 10000000, ErrorMessage = "Transfer amount must be between ₦50 and ₦10,000,000.")]
    public decimal Amount { get; set; }

    [Required, MaxLength(20)]
    public string ReceiverAccountNumber { get; set; } = string.Empty;

    public string? ClientReference { get; set; } 

    [MaxLength(255)]
    public string? Description { get; set; }
}