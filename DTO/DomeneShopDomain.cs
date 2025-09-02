namespace DNSUpdater.Service.DTO;

public class DomeneShopDomain
{
    public DomeneShopDomain(string domain)
    {
        Domain = domain;
    }

    public int Id { get; set; }
    public string Domain { get; set; }
}
