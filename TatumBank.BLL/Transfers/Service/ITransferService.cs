using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.BLL.Common;
using TatumBank.BLL.Transfers.DTOs;
using TatumBank.BLL.Transfers.Models;

namespace TatumBank.BLL.Transfers.Service
{
    public interface ITransferService
    {
        Task<Result<TransferResponseDto>> TransferAsync(Guid customerId, TransferRequestDto request);
    }
}
