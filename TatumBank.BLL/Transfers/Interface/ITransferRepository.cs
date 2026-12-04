using System;
using System.Collections.Generic;
using System.Text;

namespace TatumBank.BLL.Transfers.Interface
{
    public interface ITransferRepository
    {
        Task<TransferResponseDto> CreateTransferAsync(TransferRequestDto transferRequestDto);
    }
}
