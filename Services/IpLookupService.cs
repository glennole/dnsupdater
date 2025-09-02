namespace DNSUpdater.Service.Services;

public class IpLookupService : IIpLookupService
{
    private readonly HttpClient _httpClient;

    public IpLookupService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> GetPublicIpAsync()
    {
        try
        {
            // Using multiple services for reliability
            var services = new[]
            {
                "https://api.ipify.org",
                "https://icanhazip.com",
                "https://ipecho.net/plain",
                "https://checkip.amazonaws.com"
            };

            foreach (var service in services)
            {
                try
                {
                    var response = await _httpClient.GetStringAsync(service);
                    var ip = response.Trim();
                    
                    // Basic IP validation
                    if (System.Net.IPAddress.TryParse(ip, out _))
                    {
                        return ip;
                    }
                }
                catch
                {
                    // Try next service if current one fails
                    continue;
                }
            }
            
            throw new Exception("Unable to determine public IP from any service");
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to get public IP: {ex.Message}");
        }

    }
}