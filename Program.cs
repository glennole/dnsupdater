using DNSUpdater.Service;
using DNSUpdater.Service.Domain;
using DNSUpdater.Service.Services;

var builder = Host.CreateApplicationBuilder(args);

// Register HttpClient for IpLookupService
builder.Services.AddHttpClient<IIpLookupService, IpLookupService>();

// Configure DomeneShop options (if you have this)
builder.Services.Configure<DomeneShopOptions>(
    builder.Configuration.GetSection(DomeneShopOptions.SectionName));

// Register DomeneShopService (if you have this)
builder.Services.AddHttpClient<IDomeneShopService, DomeneShopService>();

builder.Services.AddSingleton<IDnsUpdaterService, DnsUpdaterService>();

// Register the Worker service
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();