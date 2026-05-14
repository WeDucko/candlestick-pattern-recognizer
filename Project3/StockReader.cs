using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project3
{
    /// <summary>
    /// Utility class for reading stock data from CSV files
    /// </summary>
    public class StockReader
    {
        /// <summary>
        /// Reads candlestick data from a CSV file
        /// Skips header row and handles parsing errors gracefully
        /// </summary>
        /// <param name="filePath">Full path to the CSV file to read</param>
        /// <returns>List of Candlestick objects parsed from the file</returns>
        public List<Candlestick> ReadCandlestickFromCsv(string filePath)
        {
            var candlesticks = new List<Candlestick>();

            // Use StreamReader with 'using' statement for automatic resource disposal
            using (var reader = new StreamReader(filePath))
            { 
                // Skip the header row (first line contains column names)
                var header = reader.ReadLine();


                // Read until end of file
                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();

                    // Skip empty lines to avoid parsing errors
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    // Parse the line into a SmartCandlestick object
                    var candlestick = new SmartCandlestick(line);
                    candlesticks.Add(candlestick);
                }
            }
            return candlesticks;
        }

    }
}
