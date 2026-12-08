using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.BLL.Admins.DTOs;
using TatumBank.Domain.Enums;

namespace TatumBank.BLL.Admins.Interface
{
    public interface IAdminAccountRepository
    {
        Task<IEnumerable<AdminAccountResponseDto>> GetPagedAsync(int page, int pageSize);
        Task<int> CountAsync();
        Task<AdminAccountResponseDto?> GetByAccountNumberAsync(string accountNumber);
        Task<bool> UpdateStatusAsync(string accountNumber, AccountStatus newStatus, AccountStatus expectedStatus);
        Task<bool> CloseAsync(string accountNumber);

    }
}
