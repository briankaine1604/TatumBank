using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.BLL.Transfers.DTOs;
using TatumBank.Domain.Entities;

namespace TatumBank.BLL.Transfers.Interface
{
    public interface ITransferRepository
    {
        Task<bool> ClientReferenceExistsAsync(Guid senderAccountId, string clientReference);

        Task<decimal?> DebitAsync(Guid accountId, decimal amount);
        Task<decimal?> CreditAsync(Guid accountId, decimal amount);

        Task AddTransferAsync(Transfer transfer);
        Task AddTransactionAsync(Transaction transaction);
    }
}
