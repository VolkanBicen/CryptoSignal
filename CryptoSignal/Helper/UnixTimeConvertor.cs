using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoSignal.Helper
{
   public static class UnixTimeConvertor
    {
        public static DateTime FromUnix(long unixTime)
        {
            // saniye mi milisaniye mi ayır
            return unixTime > 9999999999 // 10 basamaktan büyükse milisaniye
                ? DateTimeOffset.FromUnixTimeMilliseconds(unixTime).LocalDateTime
                : DateTimeOffset.FromUnixTimeSeconds(unixTime).LocalDateTime;
        }
    }
}
