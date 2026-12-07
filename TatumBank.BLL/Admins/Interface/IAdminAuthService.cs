using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.BLL.Admins.DTOs;

namespace TatumBank.BLL.Admins.Interface
{
    public interface IAdminAuthService
    {
        Task<AdminLoginResponseDto?> LoginAsync(AdminLoginDtos request);
    }
}
