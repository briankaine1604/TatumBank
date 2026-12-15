using TatumBank.Domain.Enums;

namespace TatumBank.Domain.Entities
{
    public class LedgerEntry
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid LedgerAccountId { get; set; }
        public TransactionType Type { get; set; }
        public TransactionCategory Category { get; set; }
        public decimal Amount { get; set; }
        public decimal BalanceAfter { get; set; }
        public string Reference { get; set; } = string.Empty;
        public string? Description { get; set; }
        public Guid? BillPaymentId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}