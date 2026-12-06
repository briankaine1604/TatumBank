using System;
using System.Collections.Generic;
using System.Text;
using TatumBank.BLL.BillPayments.ProviderSelection.DTOs;

namespace TatumBank.BLL.BillPayments.ProviderSelection.Models;
public class SwitchProviderResult
{
    public SwitchProviderOutcome Outcome { get; set; }
    public ProviderSettingResponseDto? MyProperty { get; set; }
}
