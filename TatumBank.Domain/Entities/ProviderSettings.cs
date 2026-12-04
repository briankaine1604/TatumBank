using TatumBank.Domain.Enums;

namespace TatumBank.Domain.Entities;

public class ProviderSettings
{
    public int Id { get; set; } = 1;
    public BillProvider ActiveProvider { get; set; }
    public Guid? UpdatedByAdminId { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}