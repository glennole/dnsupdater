using DNSUpdater.Service.DTO;
using DNSUpdater.Service.Services;

namespace DNSUpdater.Service.Domain;

public class DnsUpdaterService : IDnsUpdaterService
{
    private readonly IDomeneShopService _domeneShopService;
    private readonly IIpLookupService _ipLookupService;
    private readonly ILogger<DnsUpdaterService> _logger;
    private string _previousIp;

    public DnsUpdaterService(IDomeneShopService domeneShopService, IIpLookupService ipLookupService, ILogger<DnsUpdaterService> logger)
    {
        _domeneShopService = domeneShopService;
        _ipLookupService = ipLookupService;
        _logger = logger;
    }

    public async Task CheckAndUpdateDnsRecordsAsync()
    {
        string currentIp = await _ipLookupService.GetPublicIpAsync();
        _logger.LogInformation("Current public IP: {ip}", currentIp);
        if (_previousIp == currentIp)
        {
            _logger.LogInformation("Current public IP is the same as last time. Skipping update.");
            return;
        }
        _previousIp = currentIp;
        foreach (var domain in await _domeneShopService.GetDomainsAsync())
        {
            foreach (var record in await _domeneShopService.GetTypeADnsRecordsAsync(domain.Id))
            {
                if (record.Type == "A" && record.Data != currentIp && IsIpValid(record.Data))
                {
                    _logger.LogWarning("Updating DNS A record for domain {domainId} from {oldIp} to {newIp}", domain.Id, record.Data, currentIp);
                    record.Data = currentIp;
                    await _domeneShopService.UpdateTypeADnsRecordAsync(domain.Id, record);
                }
                else
                {
                    _logger.LogInformation("DNS A record for domain {domainId} is up to date", domain.Id);
                }
            }
        }
    }

    private bool IsIpValid(string ip)
    {
        if (string.IsNullOrWhiteSpace(ip))
            return false;
        
        return System.Net.IPAddress.TryParse(ip, out var ipAddress) && 
               ipAddress.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork;
    }
}