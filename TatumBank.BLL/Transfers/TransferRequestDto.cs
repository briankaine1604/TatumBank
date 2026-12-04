using System.ComponentModel.DataAnnotations;

namespace TatumBank.BLL.Transfers;

public class TransferRequestDto
{
    [Range(1, 100000000)]
    public decimal Amount { get; set; }

    [Required, MaxLength(20)]
    public string ReceiverAccountNumber { get; set; } = string.Empty;

    [Required, MaxLength(40)]
    public string ClientReference { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? Description { get; set; }
}