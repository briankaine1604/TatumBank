using TatumBank.Domain.Enums;

namespace TatumBank.Domain.Entities;

public class ProviderSwitchLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid AdminId { get; set; }
    public BillType BillType { get; set; }
    public BillProvider FromProvider { get; set; }
    public BillProvider ToProvider { get; set; }
    public DateTime SwitchedAt { get; set; } = DateTime.UtcNow;
}