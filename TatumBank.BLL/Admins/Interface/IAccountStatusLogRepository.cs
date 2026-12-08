using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.Domain.Entities;

namespace TatumBank.BLL.Admins.Interface
{
    public interface IAccountStatusLogRepository
    {
        Task AddAsync(AccountStatusLog log);
    }
}
