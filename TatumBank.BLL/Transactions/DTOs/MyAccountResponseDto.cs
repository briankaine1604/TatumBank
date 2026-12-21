using TatumBank.Domain.Enums;

namespace TatumBank.BLL.Transactions.DTOs;

public class MyAccountResponseDto
{
    public string AccountNumber { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public AccountStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}
