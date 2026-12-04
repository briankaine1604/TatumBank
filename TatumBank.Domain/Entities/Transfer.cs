using TatumBank.Domain.Enums;

namespace TatumBank.Domain.Entities
{
    public class Transfer
    {
        public Guid Id { get; set; }= Guid.NewGuid();
        public Guid SenderAccountId { get; set; }
        public string ReceiverAccountNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public TransferStatus Status { get; set; } = TransferStatus.Pending;
        public string ClientReference { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
