using DNSUpdater.Service.DTO;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace DNSUpdater.Service.Services;

public class DomeneShopService : IDomeneShopService
{
    private readonly HttpClient _httpClient;
    private readonly DomeneShopOptions _options;
    private const string BASE_URL = "https://api.domeneshop.no/v0";

    public DomeneShopService(HttpClient httpClient, IOptions<DomeneShopOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;

        // Set up basic authentication header
        var credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{_options.Token}:{_options.Secret}"));
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
    }

    public async Task<IEnumerable<DomeneShopDomain>> GetDomainsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync($"{BASE_URL}/domains");
            response.EnsureSuccessStatusCode();

            var jsonContent = await response.Content.ReadAsStringAsync();
            var domains = JsonSerializer.Deserialize<IEnumerable<DomeneShopDomain>>(jsonContent,
                new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

            return domains ?? Enumerable.Empty<DomeneShopDomain>();
        }
        catch (HttpRequestException ex)
        {
            throw new Exception($"Failed to retrieve domains from DomeneShop API: {ex.Message}", ex);
        }
        catch (JsonException ex)
        {
            throw new Exception($"Failed to parse domains response: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            throw new Exception($"Unexpected error while getting domains: {ex.Message}", ex);
        }
    }

    /* Implement this function */
    public async Task<IEnumerable<DnsTypeARecord>> GetTypeADnsRecordsAsync(int domainId)
    {
        var response = await _httpClient.GetAsync($"{BASE_URL}/domains/{domainId}/dns?type=A");
        response.EnsureSuccessStatusCode();


        var jsonContent = await response.Content.ReadAsStringAsync();
        IEnumerable<DnsTypeARecord>? dnsRecords = JsonSerializer.Deserialize<IEnumerable<DnsTypeARecord>>(jsonContent,
            new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

        return dnsRecords ?? Enumerable.Empty<DnsTypeARecord>();
    }

    public async Task UpdateTypeADnsRecordAsync(int domainId, DnsTypeARecord record)
    {
        try
        {
            var jsonContent = JsonSerializer.Serialize(record, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{BASE_URL}/domains/{domainId}/dns/{record.Id}", content);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
           
        }
        catch (HttpRequestException ex)
        {
            throw new Exception($"Failed to update DNS record for domain {domainId}: {ex.Message}", ex);
        }
        catch (JsonException ex)
        {
            throw new Exception($"Failed to serialize/deserialize DNS record: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            throw new Exception($"Unexpected error while updating DNS record: {ex.Message}", ex);
        }
    }
}