using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoSignal.Helper
{
    public static class TimeHelper
    {
        public static long BinanceTimestamps(string date)
        {
            var Date = DateTime.ParseExact(date, "dd-MM-yyyy", CultureInfo.InvariantCulture);
            long Time = new DateTimeOffset(Date, TimeSpan.Zero).ToUnixTimeMilliseconds();

            return (Time);
        }
    }
}
