using CryptoSignal.Model;
using Skender.Stock.Indicators;

namespace CryptoSignal.Interface
{
    internal interface IMarketDataProvider
    {
        Task<List<Quote>> GetKlinesAsync(KlineRequest request);
    }
}
