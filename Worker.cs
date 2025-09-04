using DNSUpdater.Service.Domain;
using DNSUpdater.Service.DTO;
using DNSUpdater.Service.Services;

namespace DNSUpdater.Service;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IDnsUpdaterService _dnsUpdaterService;
    private readonly IConfiguration _configuration;
    
    public Worker(ILogger<Worker> logger, IDnsUpdaterService dnsUpdaterService, IConfiguration configuration)
    {
        _logger = logger;
        _dnsUpdaterService = dnsUpdaterService;
        _configuration = configuration;
    }
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        int checkIntervalInMinutes = _configuration.GetValue<int>("CheckIntervalInMinutes", 10);
        int delayInMilliseconds = checkIntervalInMinutes * 60 * 1000;
        
        while (!stoppingToken.IsCancellationRequested)
        {
            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                
                try
                {
                    await _dnsUpdaterService.CheckAndUpdateDnsRecordsAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to get public IP");
                }
            }

            await Task.Delay(delayInMilliseconds, stoppingToken);
        }
    }
}