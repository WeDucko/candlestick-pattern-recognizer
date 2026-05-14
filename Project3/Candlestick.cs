using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;

namespace Project3
{
    /// <summary>
    /// Represents a single candlestick data point containing stock price and volume information
    /// </summary>
    public class Candlestick
    {
        // Properties representing stock data for a single trading period
        public DateTime date { get; set; }    // Date of the trading period
        public Decimal open { get; set; }     // Opening price
        public Decimal high { get; set; }     // Highest price during the period
        public Decimal low { get; set; }      // Lowest price during the period
        public Decimal close { get; set; }    // Closing price
        public ulong volume { get; set; }     // Number of shares traded

        /// <summary>
        /// Default constructor - creates an empty candlestick
        /// </summary>
        public Candlestick() { }

        /// <summary>
        /// Constructor that creates a candlestick with specified values
        /// </summary>
        /// <param name="date">The date of the trading period</param>
        /// <param name="open">The opening price</param>
        /// <param name="high">The highest price</param>
        /// <param name="low">The lowest price</param>
        /// <param name="close">The closing price</param>
        /// <param name="volume">The number of shares traded</param>
        public Candlestick(DateTime date, decimal open, decimal high, decimal low, decimal close, ulong volume)
        {
            this.date = date;
            this.open = open;
            this.high = high;
            this.low = low;
            this.close = close;
            this.volume = volume;
        }

        /// <summary>
        /// Copy constructor - creates a new candlestick from an existing one
        /// </summary>
        /// <param name="source">The source candlestick to copy from</param>
        public Candlestick(Candlestick source)
        {
            date = source.date;
            open = source.open;
            high = source.high;
            low = source.low;
            close = source.close;
            volume = source.volume;
        }
        /// <summary>
        /// Constructor that parses a CSV line into a Candlestick object
        /// Supports multiple date formats including ISO 8601
        /// </summary>
        /// <param name="data">CSV line with format: Date,Open,High,Low,Close,Volume,...</param>
        public Candlestick(string data)
        {
            // Define separators for CSV parsing
            var seperators = new char[] { ',', '\"' };
            var values = data.Split(seperators,StringSplitOptions.RemoveEmptyEntries);

            // Validate that we have at least 6 values
            if (values.Length < 6)
            {
                throw new ArgumentException($"Invalid data format. Expected at least 6 values but got {values.Length}");
            }

            // Only use the first 6 columns: Date, Open, High, Low, Close, Volume
            // Additional columns (Ticker, Period, Sector, logReturn, etc.) are ignored
            try
            {
                // Try multiple date formats for flexibility

                // Format 1: ISO 8601 with timezone (e.g., 1999-11-18T05:00:00.000Z)
                if (!DateTime.TryParseExact(values[0], "yyyy-MM-ddTHH:mm:ss.fffZ", 
                    CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out DateTime parsedDate))
                {
                    // Format 2: Simple date format (e.g., 1999-11-18)
                    if (!DateTime.TryParseExact(values[0], "yyyy-MM-dd", 
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
                    {
                        // Format 3: Try general parsing as last resort
                        if (!DateTime.TryParse(values[0], out parsedDate))
                        {
                            throw new FormatException($"Unable to parse date: '{values[0]}'");
                        }
                    }
                }
                date = parsedDate;

                // Parse price values and round to 2 decimal places
                open = Math.Round(decimal.Parse(values[1]), 2);
                high = Math.Round(decimal.Parse(values[2]), 2);
                low = Math.Round(decimal.Parse(values[3]), 2);
                close = Math.Round(decimal.Parse(values[4]), 2);

                // Parse volume as unsigned long integer
                volume = ulong.Parse(values[5]);
            }
            catch (Exception ex)
            {
                // Provide detailed error message for debugging
                throw new ArgumentException($"Error parsing candlestick data: {ex.Message}. Data: {data}", ex);
            }
        }
    }
}