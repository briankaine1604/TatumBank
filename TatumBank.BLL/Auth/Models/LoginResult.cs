using TatumBank.BLL.Auth.DTOs;

namespace TatumBank.BLL.Auth.Models
{
    internal class LoginResult
    {
        public LoginOutcome Outcome { get; set; }
        public LoginResponseDto? Response { get; set; } //only on sucessful login
        public DateTime? LockedUntil { get; set; } // when user has to wait after too many failed attempts
    }
}
