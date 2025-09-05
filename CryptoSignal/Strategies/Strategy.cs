using CryptoSignal.Interface;
using Skender.Stock.Indicators;
using System;
using System.Collections.Generic;


namespace CryptoSignal.Strategies
{
    public class Strategy : IStrategy
    {
        public void Basic(List<Quote> quotes, decimal cash, decimal coin)
        {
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

            Console.WriteLine($"\nFinal Cash: {cash:F2}, Final Coin: {coin:F4}, Final Coin Değeri: {coin * quotes.Last().Close}");
            
        }
    }
}
