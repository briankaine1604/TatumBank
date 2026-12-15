using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using TatumBank.BLL.Accounts.Interface;
using TatumBank.BLL.Accounts.Models;
using TatumBank.BLL.BillPayments.DTOs;
using TatumBank.BLL.BillPayments.Interface;
using TatumBank.BLL.BillPayments.Models;
using TatumBank.BLL.BillPayments.Providers;
using TatumBank.BLL.Common;
using TatumBank.BLL.Common.Interface;
using TatumBank.BLL.Customers.Interface;
using TatumBank.Domain.Entities;
using TatumBank.Domain.Enums;

namespace TatumBank.BLL.BillPayments.Services
{
    public class PurchaseBillService : IPurchaseBillService
    {
        private readonly IAccountRepository _accountRepository;
        private readonly IBillPaymentRepository _billPaymentRepository;
        private readonly IBillProviderFactory _providerFactory;
        private readonly ILedger _ledger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<PurchaseBillService> _logger;
        private readonly ICustomerRepository _customerRepository;
        private readonly HybridCache _cache;

        public PurchaseBillService(
            IAccountRepository accountRepository,
            IBillPaymentRepository billPaymentRepository,
            IBillProviderFactory providerFactory,
            ILedger ledger,
            IUnitOfWork unitOfWork,
            ILogger<PurchaseBillService> logger,
            HybridCache cache,
            ICustomerRepository customerRepository)
        {
            _accountRepository = accountRepository;
            _billPaymentRepository = billPaymentRepository;
            _providerFactory = providerFactory;
            _ledger = ledger;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _cache = cache;
            _customerRepository = customerRepository;
        }

        public async Task<PurchaseBillResult> AirtimePurchaseAsync(Guid customerId, AirtimePurchaseRequestDto request)
        {
            var account = await _accountRepository.GetByCustomerIdAsync(customerId);

            if (account == null)
            {
                return new PurchaseBillResult { Outcome = BuyBillOutcome.AccountNotFound };
            }

            if (account.Status != AccountStatus.Active)
            {
                return new PurchaseBillResult { Outcome = BuyBillOutcome.AccountFrozen };
            }

            if (!Enum.IsDefined(typeof(Network), request.Network))
            {
                return new PurchaseBillResult
                {
                    Outcome = BuyBillOutcome.InvalidNetwork
                };
            }

            var provider = await _providerFactory.GetActiveProviderAsync(BillType.Airtime);
            return await ExecutePurchaseAsync(account, provider, BillType.Airtime, request.Network, request.PhoneNumber, request.Amount, null, request.ClientReference);

        }

        public async Task<PurchaseBillResult> DataPurchaseAsync(Guid customerId, DataPurchaseRequestDto request)
        {
            var account = await _accountRepository.GetByCustomerIdAsync(customerId);

            if (account == null)
            {
                return new PurchaseBillResult { Outcome = BuyBillOutcome.AccountNotFound };
            }

            if (account.Status != AccountStatus.Active)
            {
                return new PurchaseBillResult { Outcome = BuyBillOutcome.AccountFrozen };
            }

            var provider = await _providerFactory.GetActiveProviderAsync(BillType.Data);

            var plans = await provider.ListDataPlansAsync(request.Network);

            var plan = plans.FirstOrDefault(p => p.Code == request.DataPlanCode);

            if (plan == null)
            {
                return new PurchaseBillResult { Outcome = BuyBillOutcome.InvalidDataPlan };
            }

            return await ExecutePurchaseAsync(account, provider, BillType.Data, request.Network, request.PhoneNumber, plan.Price, request.DataPlanCode, request.ClientReference);
        }

    //    public async Task<PurchaseBillResult> BuyAsync(Guid customerId, PurchaseBillRequestDto request)
    //    {
    //        var account = await _accountRepository.GetByCustomerIdAsync(customerId);

    //        if (account == null)
    //        {
    //            return new PurchaseBillResult { Outcome = BuyBillOutcome.AccountNotFound };
    //        }

    //        if (account.Status != AccountStatus.Active)
    //        {
    //            return new PurchaseBillResult { Outcome = BuyBillOutcome.AccountFrozen };
    //        }
    //        if (account.Status != AccountStatus.Active)
    //        {
    //            return new PurchaseBillResult { Outcome = BuyBillOutcome.AccountFrozen };
    //        }

    //        // Validate bill type
    //        if (!Enum.IsDefined(typeof(BillType), request.BillType))
    //        {
    //            return new PurchaseBillResult
    //            {
    //                Outcome = BuyBillOutcome.InvalidBillType
    //            };
    //        }
    //        if (!Enum.IsDefined(typeof(Network), request.Network))
    //        {
    //            return new PurchaseBillResult
    //            {
    //                Outcome = BuyBillOutcome.InvalidNetwork
    //            };
    //        }

    //        var provider = await _providerFactory.GetActiveProviderAsync(request.BillType);

    //        var amount = request.Amount;

    //        if (request.BillType == BillType.Data)
    //        {
    //            var plans = await provider.ListDataPlansAsync(request.Network);
    //            var plan = plans.FirstOrDefault(p => p.Code == request.DataPlanCode);

    //            if (plan == null)
    //            {
    //                return new PurchaseBillResult { Outcome = BuyBillOutcome.InvalidDataPlan };
    //            }

    //            amount = plan.Price;
    //        }

    //        if (await _billPaymentRepository.GetByClientReferenceAsync(request.ClientReference, account.Id) != null)
    //        {
    //            return new PurchaseBillResult { Outcome = BuyBillOutcome.DuplicateReference };
    //        }

    //        var payment = new BillPayment
    //        {
    //            AccountId = account.Id,
    //            BillType = request.BillType,
    //            Provider = provider.Provider,
    //            Network = request.Network,
    //            PhoneNumber = request.PhoneNumber,
    //            DataPlanCode = request.DataPlanCode,
    //            Amount = amount,
    //            Status = BillPaymentStatus.Pending,
    //            RequestId = VtpassRequestId.New(),
    //            ClientReference = request.ClientReference
    //        };

    //        _unitOfWork.Begin();

    //        try
    //        {
    //            await _billPaymentRepository.AddAsync(payment);

    //            var debit = await _ledger.CollectBillPaymentAsync(
    //account.Id, payment.Provider, amount, $"BILL-{payment.RequestId}",
    //$"{payment.BillType} {payment.Network} {payment.PhoneNumber}",
    //payment.Id);

    //            if (!debit.IsSuccess)
    //            {
    //                _unitOfWork.Rollback();
    //                return new PurchaseBillResult { Outcome = DebitOutcome(debit.Status) };
    //            }

    //            _unitOfWork.Commit();
    //        }
    //        catch
    //        {
    //            _unitOfWork.Rollback();
    //            throw;
    //        }

           

    //        ProviderPaymentResult result;
    //        try
    //        {
    //             result = await provider.BuyAsync(new ProviderPaymentRequest
    //            {
    //                RequestId = payment.RequestId,
    //                Amount = amount,
    //                BillType = payment.BillType,
    //                Network = payment.Network,
    //                PhoneNumber = payment.PhoneNumber,
    //                DataPlanCode = payment.DataPlanCode
    //            });
    //        }
    //        catch (Exception ex)
    //        {
    //            result = new ProviderPaymentResult
    //            {
    //                Outcome = ProviderOutcome.Unknown,
    //                ProviderMessage = $"Provider call failed: {ex.Message}"
    //            };
    //        }

    //        payment.Status = result.Outcome switch
    //        {
    //            ProviderOutcome.Success => BillPaymentStatus.Success,
    //            ProviderOutcome.Pending => BillPaymentStatus.Pending,
    //            ProviderOutcome.Failed => BillPaymentStatus.Failed,
    //            _ => BillPaymentStatus.Unknown
    //        };

    //        payment.ProviderReference = result.ProviderReference;
    //        payment.ProviderMessage = result.ProviderMessage;

    //        _unitOfWork.Begin();

    //        try
    //        {
    //            await _billPaymentRepository.UpdateAsync(payment);

    //            if (payment.Status == BillPaymentStatus.Failed)
    //            {
    //                var refund = await _ledger.RefundBillPaymentAsync(
    //account.Id, payment.Provider, amount, $"BILL-{payment.RequestId}-R",
    //"Reversal of failed bill payment",
    //payment.Id);

    //                if (!refund.IsSuccess)
    //                    throw new InvalidOperationException($"Refund failed for payment {payment.Id}: {refund.Status}");
    //            }

    //            _unitOfWork.Commit();
    //        }
    //        catch
    //        {
    //            _unitOfWork.Rollback();
    //            throw;
    //        }

    //        return new PurchaseBillResult
    //        {
    //            Outcome = OutcomeFor(payment.Status),
    //            Payment = ToDto(payment)
    //        };
    //    }

        private static BuyBillOutcome OutcomeFor(BillPaymentStatus status) => status switch
        {
            BillPaymentStatus.Success => BuyBillOutcome.Success,
            BillPaymentStatus.Failed => BuyBillOutcome.Failed,
            BillPaymentStatus.Pending => BuyBillOutcome.Pending,
            _ => BuyBillOutcome.Unknown
        };

        private static BuyBillOutcome DebitOutcome(AccountMovementStatus status) => status switch
        {
            AccountMovementStatus.AccountNotFound => BuyBillOutcome.AccountNotFound,
            AccountMovementStatus.AccountNotActive => BuyBillOutcome.AccountFrozen,
            AccountMovementStatus.InsufficientFunds => BuyBillOutcome.InsufficientFunds,
            _ => BuyBillOutcome.Unknown
        };

        private static BillPaymentResponseDto ToDto(BillPayment payment) => new()
        {
            Id = payment.Id,
            BillType = payment.BillType,
            Network = payment.Network,
            PhoneNumber = payment.PhoneNumber,
            Amount = payment.Amount,
            Status = payment.Status,
            ClientReference = payment.ClientReference,
            Message = payment.ProviderMessage,
            CreatedAt = payment.CreatedAt
        };

        public async Task<PurchaseBillResult> CheckStatusAsync(string requestId)
        {
            var payment = await _billPaymentRepository.GetByRequestIdAsync(requestId);
            if (payment == null)
                return new PurchaseBillResult { Outcome = BuyBillOutcome.PaymentNotFound };

            if (payment.Status is BillPaymentStatus.Success or BillPaymentStatus.Failed)
                return new PurchaseBillResult { Outcome = OutcomeFor(payment.Status), Payment = ToDto(payment) };

            var provider = _providerFactory.GetProvider(payment.Provider);
            var result = await provider.CheckStatusAsync(payment.RequestId);

            var newStatus = result.Outcome switch
            {
                ProviderOutcome.Success => BillPaymentStatus.Success,
                ProviderOutcome.Failed => BillPaymentStatus.Failed,
                _ => payment.Status
            };

            if (newStatus == payment.Status)
                return new PurchaseBillResult { Outcome = OutcomeFor(payment.Status), Payment = ToDto(payment) };

            payment.Status = newStatus;
            payment.ProviderReference = result.ProviderReference ?? payment.ProviderReference;
            payment.ProviderMessage = result.ProviderMessage;

            _unitOfWork.Begin();
            try
            {
                await _billPaymentRepository.UpdateAsync(payment);

                if (newStatus == BillPaymentStatus.Failed)
                {
                    var refund = await _ledger.RefundBillPaymentAsync(
    payment.AccountId, payment.Provider, payment.Amount, $"BILL-{payment.RequestId}-R",
    "Reversal of failed bill payment", payment.Id);

                    if (!refund.IsSuccess)
                        throw new InvalidOperationException($"Refund failed for payment {payment.Id}: {refund.Status}");
                }

                _unitOfWork.Commit();
            }
            catch
            {
                _unitOfWork.Rollback();
                throw;
            }

            return new PurchaseBillResult { Outcome = OutcomeFor(payment.Status), Payment = ToDto(payment) };
        }

        public async Task<List<BillPaymentResponseDto>> CheckOpenPaymentsAsync()
        {
            var results = new List<BillPaymentResponseDto>();

            foreach (var payment in await _billPaymentRepository.GetOpenAsync(20))
            {
                var result = await CheckStatusAsync(payment.RequestId);
                if (result.Payment != null)
                    results.Add(result.Payment);
            }

            return results;
        }


        public async Task<IReadOnlyList<DataPlanDto>> GetDataPlansAsync(Network network)
        {
            var provider = await _providerFactory.GetActiveProviderAsync(BillType.Data);
            return await GetPlansAsync(provider, network);
        }

        private async Task<IReadOnlyList<DataPlanDto>> GetPlansAsync(IBillProvider provider, Network network)
        {
            return await _cache.GetOrCreateAsync(
                $"dataplans:{provider.Provider}:{network}",
                async ct => await provider.ListDataPlansAsync(network),
                new HybridCacheEntryOptions { Expiration = TimeSpan.FromHours(1) });
        }

        private async Task<PurchaseBillResult> ExecutePurchaseAsync(Account account,IBillProvider provider, BillType billType,Network network,string phoneNumber,decimal amount,string? dataPlanCode,string clientReference)
        {
            var customer = await _customerRepository.GetByIdAsync(account.CustomerId);

            if (customer == null)
            {
                return new PurchaseBillResult { Outcome = BuyBillOutcome.AccountNotFound };
            }
            if (await _billPaymentRepository.GetByClientReferenceAsync(clientReference, account.Id) != null)
            {
                return new PurchaseBillResult { Outcome = BuyBillOutcome.DuplicateReference };
            }

            var payment = new BillPayment
            {
                AccountId = account.Id,
                BillType = billType,
                Provider = provider.Provider,
                Network = network,
                PhoneNumber = phoneNumber,
                DataPlanCode = dataPlanCode,
                Amount = amount,
                Status = BillPaymentStatus.Pending,
                RequestId = VtpassRequestId.New(),
                ClientReference = clientReference
            };

            _unitOfWork.Begin();

            try
            {
                await _billPaymentRepository.AddAsync(payment);
                var debit = await _ledger.CollectBillPaymentAsync(
                account.Id, payment.Provider, amount, $"BILL-{payment.RequestId}",
                $"{payment.BillType} {payment.Network} {payment.PhoneNumber}",
                 payment.Id);

                if (!debit.IsSuccess)
                {
                    _unitOfWork.Rollback();
                    return new PurchaseBillResult { Outcome = DebitOutcome(debit.Status) };
                }

                _unitOfWork.Commit();
            }
            catch
            {
                _unitOfWork.Rollback();
                throw;
            }

            ProviderPaymentResult result;
            try
            {
                result = await provider.BuyAsync(new ProviderPaymentRequest
                {
                    RequestId = payment.RequestId,
                    Amount = amount,
                    BillType = payment.BillType,
                    Network = payment.Network,
                    PhoneNumber = payment.PhoneNumber,
                    DataPlanCode = payment.DataPlanCode,
                    CustomerName = $"{customer.FirstName} {customer.LastName}".Trim(),
                    Email = customer.Email,
                    AccountNumber = account.AccountNumber
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Provider {Provider} crashed while buying for payment {RequestId}",
                    payment.Provider, payment.RequestId);

                result = new ProviderPaymentResult
                {
                    Outcome = ProviderOutcome.Unknown,
                    ProviderMessage = "We couldn't confirm your purchase yet. We'll check and update you shortly."
                };
            }

            payment.Status = result.Outcome switch
            {
                ProviderOutcome.Success => BillPaymentStatus.Success,
                ProviderOutcome.Pending => BillPaymentStatus.Pending,
                ProviderOutcome.Failed => BillPaymentStatus.Failed,
                _ => BillPaymentStatus.Unknown
            };

            payment.ProviderReference = result.ProviderReference;
            payment.ProviderMessage = result.ProviderMessage;

            _unitOfWork.Begin();

            try
            {
                await _billPaymentRepository.UpdateAsync(payment);

                if (payment.Status == BillPaymentStatus.Failed)
                {
                    var refund = await _ledger.RefundBillPaymentAsync(
    account.Id, payment.Provider, amount, $"BILL-{payment.RequestId}-R",
    "Reversal of failed bill payment",
    payment.Id);

                    if (!refund.IsSuccess)
                        throw new InvalidOperationException($"Refund failed for payment {payment.Id}: {refund.Status}");
                }

                _unitOfWork.Commit();
            }
            catch
            {
                _unitOfWork.Rollback();
                throw;
            }

            return new PurchaseBillResult
            {
                Outcome = OutcomeFor(payment.Status),
                Payment = ToDto(payment)
            };
        }

    }
}