using CryptoSignal.Model;
using Skender.Stock.Indicators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoSignal.Interface
{
    internal interface IStrategy
    {
        void Basic (List<Quote> quotes, decimal cash, decimal coin);
    }
}
