using TatumBank.Domain.Enums;

namespace TatumBank.Domain.Entities;

public class ProviderSettings
{
    public BillType BillType { get; set; } 
    public BillProvider ActiveProvider { get; set; }
}