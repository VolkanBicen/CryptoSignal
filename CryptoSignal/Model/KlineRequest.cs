namespace CryptoSignal.Model
{
    internal class KlineRequest
    {
        public long? StartTime { get; set; } // Unix timestamp in milliseconds
        public string Symbol { get; set; }// Example: "BTCUSDT"
        public string Interval { get; set; } // Example: "1h", "1d" 
        public int Limit { get; set; }// Example: "500" mum sayısı
        public long? EndTime { get; set; } // Unix timestamp in milliseconds
        
    }
}
