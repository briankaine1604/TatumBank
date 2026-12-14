
using Microsoft.Extensions.Caching.Hybrid;
using TatumBank.BLL.BillPayments.ProviderSelection.DTOs;
using TatumBank.BLL.BillPayments.ProviderSelection.Interface;
using TatumBank.BLL.BillPayments.ProviderSelection.Models;
using TatumBank.BLL.Common.Interface;
using TatumBank.Domain.Entities;
using TatumBank.Domain.Enums;

namespace TatumBank.BLL.BillPayments.ProviderSelection.Services;

public class ProviderSettingsService : IProviderSettingsService
{
    private readonly IProviderSettingsRepository _settingsRepository;
    private readonly IProviderSwitchLogRepository _switchLogRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly HybridCache _cache;

    public ProviderSettingsService(
        IProviderSettingsRepository settingsRepository,
        IProviderSwitchLogRepository switchLogRepository,
        IUnitOfWork unitOfWork,
        HybridCache cache)
    {
        _settingsRepository = settingsRepository;
        _switchLogRepository = switchLogRepository;
        _unitOfWork = unitOfWork;
        _cache = cache;
    }

    private static string GetCacheKey(BillType billType)
        => $"ActiveProvider:{billType}";

    private static ProviderSettingResponseDto ToResponseDto(
        ProviderSettings settings)
    {
        return new ProviderSettingResponseDto
        {
            BillType = settings.BillType,
            ActiveProvider = settings.ActiveProvider
        };
    }

    public async Task<ProviderSettingResponseDto?> GetCurrentProviderAsync(
        BillType billType)
    {
        if (!Enum.IsDefined(typeof(BillType), billType))
            throw new ArgumentException("Invalid bill type.", nameof(billType));

        var settings = await _settingsRepository.GetAsync(billType);

        if (settings == null)
            return null;

        return ToResponseDto(settings);
    }

    public async Task<BillProvider> GetActiveProviderAsync(
        BillType billType)
    {
        var cacheKey = GetCacheKey(billType);

        return await _cache.GetOrCreateAsync(
            cacheKey,
            async ct =>
            {
                var settings = await _settingsRepository.GetAsync(billType)
                    ?? throw new InvalidOperationException(
                        $"ProviderSettings for {billType} is missing. Run the setup script.");

                return settings.ActiveProvider;
            });
    }

    public async Task<SwitchProviderResult> SwitchAsync(
        SwitchProviderRequestDto request,
        Guid adminId)
    {
        if (!Enum.IsDefined(typeof(BillType), request.BillType))
        {
            return new SwitchProviderResult
            {
                Outcome = SwitchProviderOutcome.InvalidBillType
            };
        }

        if (!Enum.IsDefined(typeof(BillProvider), request.Provider))
        {
            return new SwitchProviderResult
            {
                Outcome = SwitchProviderOutcome.InvalidProvider
            };
        }

        var current = await _settingsRepository.GetAsync(request.BillType);

        if (current == null)
        {
            return new SwitchProviderResult
            {
                Outcome = SwitchProviderOutcome.SettingsMissing
            };
        }

        if (current.ActiveProvider == request.Provider)
        {
            return new SwitchProviderResult
            {
                Outcome = SwitchProviderOutcome.AlreadyActive,
                Response = ToResponseDto(current)
            };
        }

        _unitOfWork.Begin();

        try
        {
            var updated = await _settingsRepository.UpdateActiveProviderAsync(
                request.BillType,
                request.Provider,
                current.ActiveProvider);

            if (!updated)
            {
                _unitOfWork.Rollback();

                var latest = await _settingsRepository.GetAsync(request.BillType);

                if (latest == null)
                {
                    return new SwitchProviderResult
                    {
                        Outcome = SwitchProviderOutcome.SettingsMissing
                    };
                }

                if (latest.ActiveProvider == request.Provider)
                {
                    return new SwitchProviderResult
                    {
                        Outcome = SwitchProviderOutcome.AlreadyActive,
                        Response = ToResponseDto(latest)
                    };
                }

                return new SwitchProviderResult
                {
                    Outcome = SwitchProviderOutcome.ChangedByAnotherAdmin,
                    Response = ToResponseDto(latest)
                };
            }

            var log = new ProviderSwitchLog
            {
                AdminId = adminId,
                BillType = request.BillType,
                FromProvider = current.ActiveProvider,
                ToProvider = request.Provider
            };

            await _switchLogRepository.AddAsync(log);

            _unitOfWork.Commit();
        }
        catch
        {
            _unitOfWork.Rollback();
            throw;
        }

        await _cache.RemoveAsync(GetCacheKey(request.BillType));

        var saved = await _settingsRepository.GetAsync(request.BillType);

        return new SwitchProviderResult
        {
            Outcome = SwitchProviderOutcome.Success,
            Response = ToResponseDto(saved!)
        };
    }
}
