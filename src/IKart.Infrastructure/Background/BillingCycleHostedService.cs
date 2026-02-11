using IKart.Application.Interfaces;

namespace IKart.Infrastructure.Background;

public sealed class BillingCycleHostedService : BackgroundService
{
    private readonly IServiceProvider _sp;
    private readonly ILogger<BillingCycleHostedService> _logger;

    public BillingCycleHostedService(IServiceProvider sp, ILogger<BillingCycleHostedService> logger)
    {
        _sp = sp;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            if (DateTime.UtcNow.Day == 1)
            {
                using var scope = _sp.CreateScope();
                var service = scope.ServiceProvider.GetRequiredService<ICreditBillingService>();
                await service.GenerateMonthlyStatementsAsync(stoppingToken);
                _logger.LogInformation("Monthly billing statements generated.");
            }

            await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
        }
    }
}
