using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.Domain.Entities;

namespace TatumBank.BLL.Common.Interface
{
    public interface ITokenService
    {
        (string token, DateTime expiresAt) CreateToken(Customer customer);
        (string token, DateTime expiresAt) CreateAdminToken(Admin admin);
    }
}
