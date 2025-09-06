using Skender.Stock.Indicators;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        decimal cash = 100m;
        decimal coin = 0m;

        // Dakikalık veri çek (son 120 dakika)
        List<Quote> quotes = await GetQuotesFromBinanceAsync("ETHUSDT", "1d", 100);

        // RSI ve SMA hesapla
        var rsiResults = quotes.GetRsi(14).ToList();  // kısa periyot
        var smaResults = quotes.GetSma(14).ToList(); // kısa periyot

        Console.WriteLine("Date\t\tClose\t\tRSI\tSMA\tSignal\tCash\tCoin");

        for (int i = 0; i < rsiResults.Count; i++)
        {
            var r = rsiResults[i];
            var s = smaResults[i];
            var q = quotes[i];   // aynı indexteki ham veri
            decimal close = q.Close;
            if (!r.Rsi.HasValue/* || !s.Sma.HasValue*/)
                continue; // hesaplama için yeterli veri yok

           
            decimal sma = (decimal)s.Sma;

            string signal = "";

            // AL sinyali
            if (r.Rsi < 70 && cash > 0 /*&& close < sma*/)
            {
                coin = cash / close;
                cash = 0;
                signal = "AL";
            }
            // SAT sinyali
            else if (r.Rsi > 50 && coin > 0)
            {
                cash = coin * close;
                coin = 0;
                signal = "SAT";
            }

            Console.WriteLine($"{quotes[i].Date:yyyy-MM-dd}\t{quotes[i].Close:F2}\t\t{r.Rsi:F2}\t{sma:F2}\t{signal}\t{cash:F2}\t{coin:F6}");

        }

        Console.WriteLine($"\nFinal Cash: {cash:F2}, Final Coin: {coin:F4}, Final Coin Değeri: {coin* quotes.Last().Close}");
    }

    static async Task<List<Quote>> GetQuotesFromBinanceAsync(string symbol, string interval, int limit)
    {
        string url = $"https://api.binance.com/api/v3/klines?symbol={symbol}&interval={interval}&limit={limit}";

        using HttpClient client = new HttpClient();
        var response = await client.GetStringAsync(url);

        var klineData = JsonSerializer.Deserialize<List<List<JsonElement>>>(response);
        List<Quote> quotes = new List<Quote>();

        foreach (var k in klineData)
        {
            quotes.Add(new Quote
            {
                Date = DateTimeOffset.FromUnixTimeMilliseconds(k[0].GetInt64()).DateTime,
                Open = decimal.Parse(k[1].GetString()),
                High = decimal.Parse(k[2].GetString()),
                Low = decimal.Parse(k[3].GetString()),
                Close = decimal.Parse(k[4].GetString(), CultureInfo.InvariantCulture),
                Volume = decimal.Parse(k[5].GetString())
            });
        }

        return quotes;
    }
}
