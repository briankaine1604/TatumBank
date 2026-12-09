using TatumBank.Domain.Enums;

namespace TatumBank.BLL.Transfers.DTOs
{
    public class TransferResponseDto
    {
        public string Reference { get; set; } = string.Empty;
        public string SenderAccountNumber { get; set; } = string.Empty;
        public string ReceiverAccountNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public TransferStatus Status { get; set; } = TransferStatus.Pending;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
