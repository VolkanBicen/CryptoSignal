using CryptoSignal;
using CryptoSignal.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using Skender.Stock.Indicators;


using var host = Host.CreateDefaultBuilder(args)
    .UseSerilog((context, services, configuration) => configuration
        .WriteTo.Console()
        .WriteTo.File("logs/log.txt", rollingInterval: RollingInterval.Day))
    .ConfigureServices((context, services) =>
    {
        services.Scan(scan => scan
                .FromAssemblyOf<Class1>()
                .AddClasses()
                .AsSelf()
                .WithTransientLifetime());
    })
    .Build();

// DI ile örnekler al ve çalıştır
var logger = host.Services.GetRequiredService<ILogger<Class1>>();
logger.LogInformation("Uygulama başladı");

try
{
    ReadCSV.LoadData("doge_sample.csv");
}
catch (Exception ex)
{

    logger.LogError(ex.Message);
}


