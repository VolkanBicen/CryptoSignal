using CryptoSignal.Helper;
using CsvHelper;
using Microsoft.Extensions.Logging;
using Skender.Stock.Indicators;
using System.Globalization;

namespace CryptoSignal.DataProvider
{
    public class ReadCSV
    {
        public static List<Quote> LoadData(string fileName)
        {
            
            try
            {
                // Dosya yolunu oluştur
                var filePath = Path.Combine(AppContext.BaseDirectory, "Data", fileName);
                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException($"Data file not found: {fileName}");
                }
                // CSV dosyasını oku
                using var reader = new StreamReader(filePath);
                // CsvHelper kullanarak CSV verilerini oku
                using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
                var quotes = new List<Quote>();
                // Dinamik kayıtları oku
                var csvData = csv.GetRecords<dynamic>();
               
                foreach (var data in csvData)
                {
                    // Özellik değerlerini dinamik olarak al
                    var dataDict = (IDictionary<string, object>)data;
                    // Unix zaman damgasını al ve datetime dönüştür
                    long unix = Convert.ToInt64(dataDict["Unix"]);
                    // Quote nesnesi oluştur ve listeye ekle
                    quotes.Add(new Quote
                    {
                        Date = UnixTimeConvertor.FromUnix(unix),
                        Open = Convert.ToDecimal(dataDict["Open"], CultureInfo.InvariantCulture),
                        High = Convert.ToDecimal(dataDict["High"], CultureInfo.InvariantCulture),
                        Low = Convert.ToDecimal(dataDict["Low"], CultureInfo.InvariantCulture),
                        Close = Convert.ToDecimal(dataDict["Close"], CultureInfo.InvariantCulture),
                        Volume = Convert.ToDecimal(dataDict["Volume DOGE"], CultureInfo.InvariantCulture),

                    });
                }

                return quotes;

            }
            catch (Exception ex)
            {

                throw new Exception($"Error reading data from file: {fileName} - " + ex.Message);
            }
        }
    }
}
