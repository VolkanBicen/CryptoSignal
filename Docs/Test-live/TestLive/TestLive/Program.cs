using Skender.Stock.Indicators;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.WebSockets;
using System.Text.Json;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static decimal cash = 100m;
    static decimal coin = 0m;
    static List<Quote> quotes = new List<Quote>();

    static async Task Main()
    {
        // Canlı WebSocket ile bağlan
        await ConnectBinanceWebSocket("ethusdt", "1m");
    }

    static async Task ConnectBinanceWebSocket(string symbol, string interval)
    {
        using var ws = new ClientWebSocket();
        var url = $"wss://stream.binance.com:9443/ws/{symbol}@kline_{interval}";
        await ws.ConnectAsync(new Uri(url), CancellationToken.None);
        Console.WriteLine("WebSocket Connected!");

        var buffer = new byte[8192];

        while (true)
        {
            var result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
            if (result.MessageType == WebSocketMessageType.Close)
                break;

            var json = Encoding.UTF8.GetString(buffer, 0, result.Count);
            var doc = JsonDocument.Parse(json);

            var k = doc.RootElement.GetProperty("k");
            bool isClosed = k.GetProperty("x").GetBoolean(); // candle closed
            decimal close = decimal.Parse(k.GetProperty("c").GetString(), CultureInfo.InvariantCulture);
            DateTime openTime = DateTimeOffset.FromUnixTimeMilliseconds(k.GetProperty("t").GetInt64()).DateTime;

            if (isClosed)
            {
                quotes.Add(new Quote { Date = openTime, Close = close });
                RunStrategy();
            }
        }
    }

    static void RunStrategy()
    {
        if (quotes.Count < 14)
        {
            Console.WriteLine("Yeterli veri yok, bekleniyor... {0}", quotes.Count);
            return; // Yeterli veri yok
        }
      

        var rsiResults = quotes.GetRsi(14).ToList();
        var smaResults = quotes.GetSma(14).ToList();

        var r = rsiResults[^1];
        var s = smaResults[^1];
        var q = quotes[^1];
        decimal close = q.Close;
        decimal sma = (decimal)s.Sma;

        string signal = "";

        if (r.Rsi < 70 && cash > 0)
        {
            coin = cash / close;
            cash = 0;
            signal = "AL";
        }
        else if (r.Rsi > 50 && coin > 0)
        {
            cash = coin * close;
            coin = 0;
            signal = "SAT";
        }
        else
            signal = "Bekle";

            Console.WriteLine($"{q.Date:yyyy-MM-dd HH:mm}\tClose:{close:F2}\tRSI:{r.Rsi:F2}\tSMA:{sma:F2}\tSignal:{signal}\tCash:{cash:F2}\tCoin:{coin:F6}");
    }
}
