using TatumBank.Domain.Entities;

namespace TatumBank.BLL.Customers.Interface
{
    public interface ICustomerRepository
    {
        Task<Customer?> GetByEmailAsync(string email);
        Task<Customer?> GetByIdAsync(Guid id);
        Task<bool> IsEmailTakenAsync(string email);
        Task AddAsync(Customer customer);
        Task UpdateAsync(Customer customer);
    }
}
