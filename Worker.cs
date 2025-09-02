using DNSUpdater.Service.Domain;
using DNSUpdater.Service.DTO;
using DNSUpdater.Service.Services;

namespace DNSUpdater.Service;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IDnsUpdaterService _dnsUpdaterService;
    
    public Worker(ILogger<Worker> logger, IDnsUpdaterService dnsUpdaterService)
    {
        _logger = logger;
        _dnsUpdaterService = dnsUpdaterService;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                
                try
                {
                    _dnsUpdaterService.CheckAndUpdateDnsRecordsAsync().Wait();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to get public IP");
                }
            }

            await Task.Delay(100000, stoppingToken);
        }
    }
}