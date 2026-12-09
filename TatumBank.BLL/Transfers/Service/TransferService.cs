using TatumBank.BLL.Accounts.Interface;
using TatumBank.BLL.Common;
using TatumBank.BLL.Common.Interface;
using TatumBank.BLL.Transfers.DTOs;
using TatumBank.BLL.Transfers.Interface;
using TatumBank.BLL.Transfers.Models;
using TatumBank.Domain.Entities;
using TatumBank.Domain.Enums;

namespace TatumBank.BLL.Transfers.Service
{
    public class TransferService : ITransferService
    {
        private readonly ITransferRepository _transferRepository;
        private readonly IAccountRepository _accountRepository;
        private readonly IUnitOfWork _unitOfWork;

        public TransferService(ITransferRepository transferRepository, IAccountRepository accountRepository, IUnitOfWork unitOfWork)
        {
            _transferRepository = transferRepository;
            _accountRepository = accountRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<TransferResult> TransferAsync(Guid customerId, TransferRequestDto request)
        {
            var receiverAccount = request.ReceiverAccountNumber.Trim();
            var clientReference = string.IsNullOrWhiteSpace(request.ClientReference)
                ? $"AUTO-{Guid.NewGuid():N}".ToUpperInvariant()
                : request.ClientReference.Trim();

            if (request.Amount <= 0 || decimal.Round(request.Amount, 2) != request.Amount)
                return new TransferResult { Outcome = TransferOutcome.InvalidAmount };

            var sender = await _accountRepository.GetByCustomerIdAsync(customerId);

            if(sender == null)
            {
                return new TransferResult { Outcome = TransferOutcome.SenderAccountNotFound };
            }

            if (await _transferRepository.ClientReferenceExistsAsync(sender.Id, clientReference))
            {
                return new TransferResult { Outcome = TransferOutcome.DuplicateReference };
            }

            var receiver = await _accountRepository.GetByAccountNumberAsync(receiverAccount);

            if (receiver == null)
            {
                return new TransferResult { Outcome = TransferOutcome.ReceiverAccountNotFound };
            }

            if (sender.Id == receiver.Id)
            {
                return new TransferResult { Outcome = TransferOutcome.SameAccount };
            }

            if (sender.Status != AccountStatus.Active)
            {
                return new TransferResult { Outcome = TransferOutcome.SenderAccountInactive };
            }

            if (receiver.Status == AccountStatus.Closed)
            {
                return new TransferResult { Outcome = TransferOutcome.ReceiverAccountInactive };
            }

            if (sender.Balance < request.Amount)
            {
                return new TransferResult { Outcome = TransferOutcome.InsufficientFunds };
            }

            var reference = $"TRF-{Guid.NewGuid():N}"[..16].ToUpperInvariant();

            var transfer = new Transfer
            {
                SenderAccountId = sender.Id,
                ReceiverAccountNumber = receiver.AccountNumber,
                Amount = request.Amount,
                Status = TransferStatus.Completed,
                ClientReference = clientReference,
                Description = request.Description
            };

            _unitOfWork.Begin();

            try
            {
                var senderBalance = await _transferRepository.DebitAsync(sender.Id, request.Amount);

                if (senderBalance == null)
                {
                    _unitOfWork.Rollback();
                    return new TransferResult { Outcome = TransferOutcome.InsufficientFunds };
                }

                await _transferRepository.AddTransferAsync(transfer);

                var receiverBalance = await _transferRepository.CreditAsync(receiver.Id, request.Amount);

                if (receiverBalance == null)
                {
                    _unitOfWork.Rollback();
                    return new TransferResult { Outcome = TransferOutcome.ReceiverAccountInactive };
                }

                await _transferRepository.AddTransactionAsync(new Transaction
                {
                    AccountId = sender.Id,
                    Type = TransactionType.Debit,
                    Category = TransactionCategory.Transfer,
                    Amount = request.Amount,
                    BalanceAfter = senderBalance.Value,
                    Reference = $"{reference}-D",
                    Description = request.Description,
                    TransferId = transfer.Id
                });

                await _transferRepository.AddTransactionAsync(new Transaction
                {
                    AccountId = receiver.Id,
                    Type = TransactionType.Credit,
                    Category = TransactionCategory.Transfer,
                    Amount = request.Amount,
                    BalanceAfter = receiverBalance.Value,
                    Reference = $"{reference}-C",
                    Description = request.Description,
                    TransferId = transfer.Id
                });

                _unitOfWork.Commit();
            }
            catch
            {
                _unitOfWork.Rollback();
                throw;
            }

            return new TransferResult
            {
                Outcome = TransferOutcome.Success,
                Response = new TransferResponseDto
                {
                    Reference = reference,
                    SenderAccountNumber = sender.AccountNumber,
                    ReceiverAccountNumber = receiver.AccountNumber,
                    Amount = transfer.Amount,
                    Status = transfer.Status,
                    Description = transfer.Description ?? string.Empty,
                    CreatedAt = TimeHelper.ToLagos(transfer.CreatedAt)
                }
            };
        }
    }
}
