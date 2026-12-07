using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.BLL.Transfers.Models;

namespace TatumBank.BLL.Transfers.Service
{
    public interface ITransferService
    {
        Task<TransferResult> TransferAsync(Guid customerId, TransferRequestDto request);
    }
}
