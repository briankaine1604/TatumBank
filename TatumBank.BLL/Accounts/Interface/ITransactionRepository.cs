using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.Domain.Entities;

namespace TatumBank.BLL.Accounts.Interface
{
    public interface ITransactionRepository
    {
        Task<Transaction?> GetByIdAsync(Guid id);

        Task<IReadOnlyList<Transaction>> GetByAccountIdAsync(Guid accountId, int page, int pageSize);

        Task<IReadOnlyList<Transaction>> GetByCustomerIdAsync(Guid customerId, int page, int pageSize);
    }
}
