using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoSignal
{
    public class Class1
    {
        private readonly ILogger<Class1> _logger;

        public Class1(ILogger<Class1> logger)
        {
            _logger = logger;
        }
        public void Run()
        {
            _logger.LogInformation("Sinyal üretildi: {Symbol} {Signal}", "BTCUSDT", "BUY");
        }
    }
}
