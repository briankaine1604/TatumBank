using Microsoft.Extensions.Caching.Hybrid;
using TatumBank.BLL.BillPayments.ProviderSelection.DTOs;
using TatumBank.BLL.BillPayments.ProviderSelection.Interface;
using TatumBank.BLL.BillPayments.ProviderSelection.Models;
using TatumBank.BLL.Common.Interface;
using TatumBank.Domain.Entities;
using TatumBank.Domain.Enums;

namespace TatumBank.BLL.BillPayments.ProviderSelection.Services
{
    public class ProviderSettingsService : IProviderSettingsService
    {
        private readonly IProviderSettingsRepository _settingsRepository;
        private readonly IProviderSwitchLogRepository _switchLogRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly HybridCache _cache;

        private const string ActiveProviderKey = "ActiveProvider";

        public ProviderSettingsService(IProviderSettingsRepository settingsRepository, IProviderSwitchLogRepository switchLogRepository, IUnitOfWork unitOfWork, HybridCache cache)
        {
            _settingsRepository = settingsRepository;
            _switchLogRepository = switchLogRepository;
            _unitOfWork = unitOfWork;
            _cache = cache;
        }
        private ProviderSettingResponseDto ToResponseDto(ProviderSettings settings)
        {
            return new ProviderSettingResponseDto
            {
                ActiveProvider = settings.ActiveProvider,
                UpdatedAt = settings.UpdatedAt,
                UpdatedByAdminId = settings.UpdatedByAdminId
            };
        }
        public async Task<ProviderSettingResponseDto?> GetCurrentProviderAsync()
        {
            var settings = await _settingsRepository.GetAsync();
            if (settings == null) return null;
            return ToResponseDto(settings);
        }

        public async Task<BillProvider> GetActiveProviderAsync()
            => await _cache.GetOrCreateAsync(ActiveProviderKey, async ct =>
            {
                var settings = await _settingsRepository.GetAsync()
                    ?? throw new InvalidOperationException("ProviderSettings row missing, run the setup script");
                return settings.ActiveProvider;
            });
        public async Task<SwitchProviderResult> SwitchAsync(SwitchProviderRequestDto request, Guid adminId)
        {
            if (!Enum.IsDefined(request.Provider))
                return new SwitchProviderResult { Outcome = SwitchProviderOutcome.InvalidProvider };

            var current = await _settingsRepository.GetAsync();
            if (current == null)
                return new SwitchProviderResult { Outcome = SwitchProviderOutcome.SettingsMissing };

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
                var updated = await _settingsRepository.UpdateActiveProviderAsync(request.Provider, current.ActiveProvider, adminId);
                if (!updated)
                {
                    _unitOfWork.Rollback();
                    var latest = await _settingsRepository.GetAsync();
                    if (latest == null)
                        return new SwitchProviderResult { Outcome = SwitchProviderOutcome.SettingsMissing };
                    return new SwitchProviderResult
                    {
                        Outcome = SwitchProviderOutcome.AlreadyActive,
                        Response = ToResponseDto(latest)
                    };
                }
                var log = new ProviderSwitchLog
                {
                    AdminId = adminId,
                    FromProvider = current.ActiveProvider,
                    ToProvider = request.Provider,
                };
                await _switchLogRepository.AddAsync(log);
                _unitOfWork.Commit();
            }
            catch{
                _unitOfWork.Rollback();
                throw;
            }

            await _cache.RemoveAsync(ActiveProviderKey);

            var saved = await _settingsRepository.GetAsync();
            return new SwitchProviderResult
            {
                Outcome = SwitchProviderOutcome.Success,
                Response = ToResponseDto(saved!)
            };
        }
    }
}
