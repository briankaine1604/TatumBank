using TatumBank.BLL.BillPayments.Interface;

namespace TatumBank.Api.Workers;

// Every 5 minutes, re-checks bill payments stuck in Pending or Unknown
// with the provider they were sent to, and refunds the ones that failed.
public class BillPaymentRecheckWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<BillPaymentRecheckWorker> _logger;
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(5);

    public BillPaymentRecheckWorker(IServiceScopeFactory scopeFactory, ILogger<BillPaymentRecheckWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var service = scope.ServiceProvider.GetRequiredService<IPurchaseBillService>();

                var checkedPayments = await service.CheckOpenPaymentsAsync();

                if (checkedPayments.Count > 0)
                {
                    _logger.LogInformation("Re-checked {Count} open bill payments", checkedPayments.Count);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Bill payment re-check round failed");
            }
        }
    }
}