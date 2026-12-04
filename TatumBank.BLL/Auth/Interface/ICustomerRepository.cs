using TatumBank.Domain.Entities;

namespace TatumBank.BLL.Auth.Interface
{
    internal interface ICustomerRepository
    {
        Task<Customer?> GetByEmailAsync(string email);
        Task<Customer?> GetByIdAsync(Guid id);
        Task<bool> IsEmailTakenAsync(string email);
        Task AddAsync(Customer customer);
        Task UpdateAsync(Customer customer);
    }
}
