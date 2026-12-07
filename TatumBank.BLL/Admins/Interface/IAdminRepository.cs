using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.Domain.Entities;

namespace TatumBank.BLL.Admins.Interface
{
    public interface IAdminRepository
    {
        Task<Admin> GetByEmailAsync(string email);
        Task<Admin> AnyAsync();
        Task AddAsync(Admin admin);

    }
}
