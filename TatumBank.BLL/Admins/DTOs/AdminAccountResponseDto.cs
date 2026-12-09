using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.Domain.Enums;

namespace TatumBank.BLL.Admins.DTOs
{
    public class AdminAccountResponseDto
    {
        public string AccountNumber { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public AccountStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public Guid AccountId { get; set; }
    }
}
