namespace DNSUpdater.Service.Services;

public interface IIpLookupService
{
    Task<string> GetPublicIpAsync();
}
