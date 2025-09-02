using DNSUpdater.Service.DTO;

namespace DNSUpdater.Service.Services;

public interface IDomeneShopService
{
     Task<IEnumerable<DomeneShopDomain>> GetDomainsAsync();
     
     Task<IEnumerable<DnsTypeARecord>> GetTypeADnsRecordsAsync(int domainId);
     
     Task UpdateTypeADnsRecordAsync(int domainId, DnsTypeARecord record);
     
}