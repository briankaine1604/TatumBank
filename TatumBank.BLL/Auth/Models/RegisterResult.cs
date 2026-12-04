using TatumBank.BLL.Auth.DTOs;

namespace TatumBank.BLL.Auth.Models
{
    public class RegisterResult
    {
        public RegisterOutcome Outcome { get; set; }
        public RegisterCustomerResponseDto? Customer { get; set; }  // only on Success
    }
}
