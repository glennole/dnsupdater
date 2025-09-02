namespace DNSUpdater.Service;

public class DomeneShopOptions
{
    public const string SectionName = "DomeneShop";
    
    public string Token { get; set; } = string.Empty;
    public string Secret { get; set; } = string.Empty;
}
