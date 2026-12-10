using System;
using System.Collections.Generic;
using System.Text;

namespace TatumBank.BLL.Admins.Models
{
    public enum AccountActionOutcome
    {
        Success = 1,
        NotFound = 2,
        NotActive = 3, 
        NotFrozen = 4,
        AlreadyClosed = 5,
        BalanceNotZero = 6

    }
}
