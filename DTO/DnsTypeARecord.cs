namespace DNSUpdater.Service.DTO;

public class DnsTypeARecord
{
    public int Id { get; set; }
    public string Host { get; set; }
    public Int16 Ttl { get; set; }
    public string Type { get; set; }
    public string Data { get; set; }
}