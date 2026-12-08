using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.Domain.Entities;

namespace TatumBank.BLL.Transactions.Interface
{
    public interface ITransactionRepository
    {
        Task<decimal?> DebitAsync(Guid accountId, decimal amount);

        Task<decimal?> CreditAsync(Guid accountId, decimal amount);

        Task AddAsync(Transaction transaction);
    }
}
