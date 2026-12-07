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
        private readonly ITokenService _tokenService;

        private const int MaxFailAttempts = 5;
        private const int LockMinutes = 15;

        public AuthService(IPasswordHasher passwordHasher,IAccountNumberGenerator accountNumberGenerator, ICustomerRepository customerRepository,IAccountRepository accountRepository,IUnitOfWork unitOfWork, ITokenService tokenService){
            _accountNumberGenerator = accountNumberGenerator;
            _accountRepository = accountRepository;
            _customerRepository = customerRepository;
            _passwordHasher = passwordHasher;
            _unitOfWork = unitOfWork;
            _tokenService = tokenService;
        }

        public async Task<LoginResult> LoginAsync(LoginRequestDto request)
        {
            var email = request.Email.Trim().ToLowerInvariant();
            var customer = await _customerRepository.GetByEmailAsync(email);

            if (customer == null)
            {
                return new LoginResult { Outcome = LoginOutcome.InvalidCredentials };
            }

            // 1. Lock check (replaces your old lock check)
            if (customer.LockedUntil is not null)
            {
                if (customer.LockedUntil > DateTime.UtcNow)
                {
                    return new LoginResult { Outcome = LoginOutcome.AccountLocked, LockedUntil = customer.LockedUntil };
                }

                // Lock has expired: start fresh
                customer.FailedLoginAttempts = 0;
                customer.LockedUntil = null;
                customer.LastFailedLoginAt = null;
                await _customerRepository.UpdateAsync(customer);
            }

            // 2. Stale attempts reset (only if you added the LastFailedLoginAt column)
            if (customer.LastFailedLoginAt is not null &&
                customer.LastFailedLoginAt < DateTime.UtcNow.AddMinutes(-LockMinutes))
            {
                customer.FailedLoginAttempts = 0;
                customer.LastFailedLoginAt = null;
            }

            // 3. Password check
            if (!_passwordHasher.Verify(request.Password, customer.PasswordHash))
            {
                customer.FailedLoginAttempts++;
                customer.LastFailedLoginAt = DateTime.UtcNow;

                if (customer.FailedLoginAttempts >= MaxFailAttempts)
                {
                    customer.LockedUntil = DateTime.UtcNow.AddMinutes(LockMinutes);
                }

                await _customerRepository.UpdateAsync(customer);
                return new LoginResult { Outcome = LoginOutcome.InvalidCredentials };
            }

            // 4. Successful login: clear everything
            if (customer.FailedLoginAttempts != 0 || customer.LockedUntil is not null || customer.LastFailedLoginAt is not null)
            {
                customer.FailedLoginAttempts = 0;
                customer.LockedUntil = null;
                customer.LastFailedLoginAt = null;
                await _customerRepository.UpdateAsync(customer);
            }

            var (token, expiresAt) = _tokenService.CreateToken(customer);

            return new LoginResult
            {
                Outcome = LoginOutcome.Success,
                Response = new LoginResponseDto
                {
                    Token = token,
                    ExpiresAt = expiresAt,
                    Customer = new CustomerResponseDto
                    {
                        Id = customer.Id,
                        Email = customer.Email,
                        FirstName = customer.FirstName,
                        LastName = customer.LastName
                    }
                }
            };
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
