using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;
using TatumBank.Domain.Entities;
using TatumBank.Domain.Enums;

namespace TatumBank.BLL.BillPayments.ProviderSelection.Interface;
public interface IProviderSettingsRepository
{
    Task<ProviderSettings?> GetAsync();
    //changes the provider only if it is still the expected one; returns false if nothing was changed.
    Task<bool> UpdateActiveProviderAsync(BillProvider newProvider, BillProvider currentProvider, Guid adminId);
}
