using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Skender.Stock.Indicators;

namespace CryptoSignal.DataProvider
{
    interface IMaketDataProvider
    {
        Task<IEnumerable<Quote>> LoadDataAsync(string fileName);
    }
}
