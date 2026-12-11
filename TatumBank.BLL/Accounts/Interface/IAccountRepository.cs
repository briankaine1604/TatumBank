using TatumBank.Domain.Entities;

namespace TatumBank.BLL.Accounts.Interface;

public interface IAccountRepository
{
    Task<Account?> GetByCustomerIdAsync(Guid customerId);
    Task<Account?> GetByAccountNumberAsync(string accountNumber);
    Task<bool> AccountNumberExistsAsync(string accountNumber);
    Task AddAsync(Account account);
    Task<Guid?> GetCustomerIdAsync(Guid accountId);
}