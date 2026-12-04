using TatumBank.Domain.Entities;

namespace TatumBank.BLL.Auth.Interface
{
    public interface IAdminRepository
    {
        Task<Admin?> GetByEmailAsync(string email);
        Task<Admin?> GetByIdAsync(Guid id);
        Task<bool> IsEmailTakenAsync(string email);
        Task AddAsync(Admin admin);
        Task UpdateAsync(Admin admin);
    }
}
