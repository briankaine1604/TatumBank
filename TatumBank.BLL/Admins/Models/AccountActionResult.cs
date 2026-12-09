using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.BLL.Admins.DTOs;

namespace TatumBank.BLL.Admins.Models
{
    public class AccountActionResult
    {
        public AccountActionOutcome Outcome { get; set; }
        public AdminAccountResponseDto? Response { get; set; }
    }
}
