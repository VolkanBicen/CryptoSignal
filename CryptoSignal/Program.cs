using CryptoSignal.DataProvider;
using CryptoSignal.Helper;
using CryptoSignal.Interface;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Logging;
using Serilog;

using var host = Host.CreateDefaultBuilder(args)
    .UseSerilog((contex,services, configuration) => configuration
        .WriteTo.Console()
        .WriteTo.File("logs/log.txt", rollingInterval: RollingInterval.Day))
    .ConfigureServices(services =>
    {
        services.AddHttpClient<IMarketDataProvider, BinanceProvider>();
    })
    .Build();

// DI ile örnekler al ve çalıştır   
var logger = host.Services.GetRequiredService<ILogger<Program>>();
var market = host.Services.GetRequiredService<IMarketDataProvider>();

logger.LogInformation("Uygulama başladı");

try
{
    var data = await market.GetKlinesAsync(new CryptoSignal.Model.KlineRequest
    {
        Symbol = "BTCUSDT",
        Interval = "1h",
        Limit = 100,
        StartTime = TimeHelper.BinanceTimestamps("24-05-2025"),
        EndTime = TimeHelper.BinanceTimestamps("25-05-2025")
    });

    foreach (var item in data)
    {
        Console.WriteLine($"{item.Date} O:{item.Open} H:{item.High} L:{item.Low} C:{item.Close} V:{item.Volume}");
    }
}
catch (Exception ex)
{

    logger.LogError(ex.Message);
}


