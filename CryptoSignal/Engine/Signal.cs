using CryptoSignal.DataProvider;
using CryptoSignal.Helper;
using CryptoSignal.Interface;
using CryptoSignal.Model;
using CryptoSignal.Strategies;
using Skender.Stock.Indicators;
namespace CryptoSignal.Engine
{
    internal class Signal : ISignal
    {
        private readonly IMarketDataProvider _dataProvider;
        private readonly IStrategy _strategy;
        public Signal(IMarketDataProvider dataProvider , IStrategy strategy)
        {
             _dataProvider = dataProvider;
            _strategy = strategy;
        }

        public async Task SignalAsync(decimal cash, decimal coin, List<Quote> quotes)
        {
            // Temel teknik göstergeleri hesapla
            var rsiResults = quotes.GetRsi(14).ToList();  // RSI Örnek


            //strayeji çalıştır
            _strategy.Basic(quotes, cash, coin);

        }
    }
}
