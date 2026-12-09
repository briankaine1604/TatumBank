using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.BLL.Admins.DTOs;
using TatumBank.BLL.Admins.Models;

namespace TatumBank.BLL.Admins.Interface
{
    public interface IAdminAccountService
    {
        Task<PagedAccountsResponseDto> GetPagedAccountsAsync(int page);
        Task<AdminAccountResponseDto?> GetAccountAsync(string accountNumber);
        Task<AccountActionResult> FreezeAsync(string accountNumber, Guid adminId);
        Task<AccountActionResult> UnfreezeAsync(string accountNumber, Guid adminId);
        Task<AccountActionResult> CloseAsync(string accountNumber, Guid adminId);
    }
}
