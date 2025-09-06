using CryptoSignal.Helper;
using CryptoSignal.Interface;
using CryptoSignal.Model;
using Skender.Stock.Indicators;
using System.Globalization;
using System.Text.Json;

namespace CryptoSignal.DataProvider
{
    internal class BinanceProvider : IMarketDataProvider
    {
        HttpClient _client;
        public BinanceProvider(HttpClient client) => _client = client;

        public async Task<List<Quote>> GetKlinesAsync(KlineRequest request)
        {
            try
            {
                string url = $"https://api.binance.com/api/v3/klines?symbol={request.Symbol}&interval={request.Interval}&limit={request.Limit}";
                
                if (request.StartTime != null && request.EndTime != null)
                {
                    url += $"&startTime={request.StartTime}&endTime={request.EndTime}";
                }
              

                var response = await _client.GetStringAsync(url);

                // JSON verisini deserialize et
                var klines = JsonSerializer.Deserialize<List<List<JsonElement>>>(response);

                var quotes = new List<Quote>(klines.Count);

                foreach (var k in klines)
                {
                    // Binance kline format indexleri:
                    // 0: openTime(ms), 1: open, 2: high, 3: low, 4: close, 5: volume(base),
                    // 6: closeTime(ms), 7: quoteVolume, 8: trades, 9: takerBuyBase, 10: takerBuyQuote, 11: ignore

                    var q = new Quote
                    {
                        Date = UnixTimeConvertor.FromUnix(k[0].GetInt64()),
                        Open = decimal.Parse(k[1].GetString(), CultureInfo.InvariantCulture),
                        High = decimal.Parse(k[2].GetString(), CultureInfo.InvariantCulture),
                        Low = decimal.Parse(k[3].GetString(), CultureInfo.InvariantCulture),
                        Close = decimal.Parse(k[4].GetString(), CultureInfo.InvariantCulture),
                        Volume = decimal.Parse(k[5].GetString(), CultureInfo.InvariantCulture)

                    };
                    quotes.Add(q);
                }

                // Skender kütüphanesi kronolojik sıralama ister; Binance zaten eskiden yeniye döner.
                // Yine de garanti için:
               // quotes.Sort((a, b) => a.Date.CompareTo(b.Date));
             
                return quotes;

            }
            catch (Exception ex)
            {

                throw new Exception("Binance'den veri çeklirken hata : " + ex.Message);
            }
        }
    }
}
