namespace DNSUpdater.Service.Domain;

public interface IDnsUpdaterService
{
    Task CheckAndUpdateDnsRecordsAsync();
}