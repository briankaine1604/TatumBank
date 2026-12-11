using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.Domain.Entities;

namespace TatumBank.BLL.Transactions.Interface
{
    public interface ITransactionRepository
    {
        Task<Transaction?> GetByIdAsync(Guid id);

        Task<IReadOnlyList<Transaction>> GetByAccountIdAsync(Guid accountId, int page, int pageSize);

        Task<IReadOnlyList<Transaction>> GetByCustomerIdAsync(Guid customerId, int page, int pageSize);
        Task<decimal?> DebitAsync(Guid accountId, decimal amount);

        Task<decimal?> CreditAsync(Guid accountId, decimal amount);

        Task AddAsync(Transaction transaction);
    }
}
