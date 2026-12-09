using TatumBank.BLL.Admins.DTOs;
using TatumBank.BLL.Admins.Interface;
using TatumBank.BLL.Admins.Models;
using TatumBank.BLL.Common.Interface;
using TatumBank.Domain.Entities;
using TatumBank.Domain.Enums;

namespace TatumBank.BLL.Admins.Services
{
    public class AdminAccountService : IAdminAccountService
    {
        private const int PageSize = 10;

        private readonly IAdminAccountRepository _accountRepository;
        private readonly IAccountStatusLogRepository _logRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AdminAccountService(
            IAdminAccountRepository accountRepository,
            IAccountStatusLogRepository logRepository,
            IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository;
            _logRepository = logRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedAccountsResponseDto> GetPagedAccountsAsync(int page)
        {
            if (page < 1) page = 1;

            var totalCount = await _accountRepository.CountAsync();
            var accounts = await _accountRepository.GetPagedAsync(page, PageSize);

            return new PagedAccountsResponseDto
            {
                CustomerAccountList = accounts.ToList(),
                Page = page,
                PageSize = PageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)PageSize)
            };
        }

        public Task<AdminAccountResponseDto?> GetAccountAsync(string accountNumber)
            => _accountRepository.GetByAccountNumberAsync(accountNumber);

        public Task<AccountActionResult> FreezeAsync(string accountNumber, Guid adminId)
            => ChangeStatusAsync(accountNumber, adminId,
                from: AccountStatus.Active, to: AccountStatus.Frozen,
                wrongStatus: AccountActionOutcome.NotActive);

        public Task<AccountActionResult> UnfreezeAsync(string accountNumber, Guid adminId)
            => ChangeStatusAsync(accountNumber, adminId,
                from: AccountStatus.Frozen, to: AccountStatus.Active,
                wrongStatus: AccountActionOutcome.NotFrozen);

        public async Task<AccountActionResult> CloseAsync(string accountNumber, Guid adminId)
        {
            var account = await _accountRepository.GetByAccountNumberAsync(accountNumber);

            if (account == null)
                return new AccountActionResult { Outcome = AccountActionOutcome.NotFound };

            if (account.Status == AccountStatus.Closed)
                return new AccountActionResult { Outcome = AccountActionOutcome.AlreadyClosed, Response = account };

            if (account.Balance != 0)
                return new AccountActionResult { Outcome = AccountActionOutcome.BalanceNotZero, Response = account };

            _unitOfWork.Begin();
            try
            {
                var closed = await _accountRepository.CloseAsync(accountNumber);

                if (!closed)
                {
                    // Something changed since we checked (money arrived, or another admin closed it)
                    _unitOfWork.Rollback();
                    var latest = await _accountRepository.GetByAccountNumberAsync(accountNumber);

                    var outcome = latest?.Status == AccountStatus.Closed
                        ? AccountActionOutcome.AlreadyClosed
                        : AccountActionOutcome.BalanceNotZero;

                    return new AccountActionResult { Outcome = outcome, Response = latest };
                }

                await _logRepository.AddAsync(new AccountStatusLog
                {
                    AccountId = account.AccountId,
                    AdminId = adminId,
                    FromStatus = account.Status,
                    ToStatus = AccountStatus.Closed
                });

                _unitOfWork.Commit();
            }
            catch
            {
                _unitOfWork.Rollback();
                throw;
            }

            var saved = await _accountRepository.GetByAccountNumberAsync(accountNumber);
            return new AccountActionResult { Outcome = AccountActionOutcome.Success, Response = saved };
        }

        // Shared by freeze and unfreeze: they only differ in the from/to status
        private async Task<AccountActionResult> ChangeStatusAsync(
            string accountNumber, Guid adminId,
            AccountStatus from, AccountStatus to, AccountActionOutcome wrongStatus)
        {
            var account = await _accountRepository.GetByAccountNumberAsync(accountNumber);

            if (account == null)
                return new AccountActionResult { Outcome = AccountActionOutcome.NotFound };

            if (account.Status != from)
                return new AccountActionResult { Outcome = wrongStatus, Response = account };

            _unitOfWork.Begin();
            try
            {
                var updated = await _accountRepository.UpdateStatusAsync(accountNumber, to, from);

                if (!updated)
                {
                    // Another admin changed it a split second before us
                    _unitOfWork.Rollback();
                    var latest = await _accountRepository.GetByAccountNumberAsync(accountNumber);
                    return new AccountActionResult { Outcome = wrongStatus, Response = latest };
                }

                await _logRepository.AddAsync(new AccountStatusLog
                {
                    AccountId = account.AccountId,
                    AdminId = adminId,
                    FromStatus = from,
                    ToStatus = to
                });

                _unitOfWork.Commit();
            }
            catch
            {
                _unitOfWork.Rollback();
                throw;
            }

            var saved = await _accountRepository.GetByAccountNumberAsync(accountNumber);
            return new AccountActionResult { Outcome = AccountActionOutcome.Success, Response = saved };
        }
    }
}