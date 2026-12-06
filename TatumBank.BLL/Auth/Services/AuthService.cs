using TatumBank.BLL.Accounts.DTOs;
using TatumBank.BLL.Accounts.Interface;
using TatumBank.BLL.Auth.DTOs;
using TatumBank.BLL.Auth.Interface;
using TatumBank.BLL.Auth.Models;
using TatumBank.BLL.Common.Interface;
using TatumBank.BLL.Customers.Interface;
using TatumBank.Domain.Entities;

namespace TatumBank.BLL.Auth.Services
{
    public class AuthService: IAuthService
    {
        private readonly IPasswordHasher _passwordHasher;
        private readonly IAccountNumberGenerator _accountNumberGenerator;
        private readonly ICustomerRepository _customerRepository;

        private readonly IAccountRepository _accountRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AuthService(IPasswordHasher passwordHasher,IAccountNumberGenerator accountNumberGenerator, ICustomerRepository customerRepository,IAccountRepository accountRepository,IUnitOfWork unitOfWork){
            _accountNumberGenerator = accountNumberGenerator;
            _accountRepository = accountRepository;
            _customerRepository = customerRepository;
            _passwordHasher = passwordHasher;
            _unitOfWork = unitOfWork;
        }

        public async Task<LoginResult> LoginAsync(LoginRequestDto request)
        {
            throw new NotImplementedException();
        }

        public async Task<RegisterResult> RegisterAsync(RegisterCustomerRequestDto request)
        {
            var email = request.Email.Trim().ToLowerInvariant();
            var firstName = request.FirstName.Trim();
            var lastName = request.LastName.Trim();
            var phoneNumber = request.PhoneNumber.Trim();

            var existingCustomer = await _customerRepository.IsEmailTakenAsync(email);
            if (existingCustomer == true) return new RegisterResult { Outcome = RegisterOutcome.EmailTaken };

            var hashedPassword = _passwordHasher.Hash(request.Password);
            string accountNumber;
            do
            {
                accountNumber = _accountNumberGenerator.Generate();
            } while (await _accountRepository.AccountNumberExistsAsync(accountNumber));


            var customer = new Customer
            {
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                PhoneNumber = phoneNumber,
                PasswordHash = hashedPassword
            };

            var account = new Account
            {
                CustomerId = customer.Id,
                AccountNumber = accountNumber,
                Balance = 0m
            };

            _unitOfWork.Begin();
            try
            {
                await _customerRepository.AddAsync(customer);
                await _accountRepository.AddAsync(account);
                _unitOfWork.Commit();
            }
            catch
            {
                _unitOfWork.Rollback();
                throw;
            }

            return new RegisterResult
            {
                Outcome = RegisterOutcome.Success,
                Response = new RegisterResponseDto
                {
                    Customer = new CustomerResponseDto
                    {
                        Id = customer.Id,
                        Email = customer.Email,
                        FirstName = customer.FirstName,
                        LastName = customer.LastName
                    },
                    Account = new AccountResponseDto
                    {
                        AccountNumber = account.AccountNumber,
                        Balance = account.Balance
                    }
                }
            };


        }

    }
}
