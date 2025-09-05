using CryptoSignal.Model;
using Skender.Stock.Indicators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoSignal.Interface
{
    internal interface ISignal
    {
        Task SignalAsync(decimal cash, decimal coin, List<Quote> quotes);
      
    }
}
