using CryptoSignal.DataProvider;
using CryptoSignal.Engine;
using CryptoSignal.Helper;
using CryptoSignal.Interface;
using CryptoSignal.Model;
using CryptoSignal.Strategies;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using Skender.Stock.Indicators;

using var host = Host.CreateDefaultBuilder(args)
    .UseSerilog((contex, services, configuration) => configuration
        .WriteTo.Console()
        .WriteTo.File("logs/log.txt", rollingInterval: RollingInterval.Day))
    .ConfigureServices(services =>
    {
        services.AddHttpClient<IMarketDataProvider, BinanceProvider>();
        services.AddSingleton<ISignal, Signal>();
        services.AddSingleton<IStrategy, testStrategy>();
    })
    .Build();

// DI ile örnekler al ve çalıştır   
var logger = host.Services.GetRequiredService<ILogger<Program>>();
var dataProvider = host.Services.GetRequiredService<IMarketDataProvider>();
var signal = host.Services.GetRequiredService<ISignal>();
var strategy = host.Services.GetRequiredService<IStrategy>();

logger.LogInformation("Uygulama başladı");

try
{
    decimal cash = 100m;
    decimal coin = 0m;
    var request = new KlineRequest
    {
        Symbol = "ETHUSDT",
        Interval = "4h",
        Limit = 1000,
    };
    // Binance veri çek 
    List<Quote> quotes = await dataProvider.GetKlinesAsync(request);
    strategy.Basic(quotes, cash, coin);

    //await signal.SignalAsync(cash, coin, quotes);

}
catch (Exception ex)
{

    logger.LogError(ex.Message);
}


