using System;
using System.Collections.Generic;

namespace Project3
{
    /// <summary>
    /// Base class for all pattern recognizers
    /// </summary>
    internal class Recognizer
    {
        /// <summary>
        /// Number of candlesticks needed for this pattern
        /// </summary>
        protected int patternLength;

        public Recognizer() 
        {
            patternLength = 1;
        }

        public Recognizer(int length)
        {
            patternLength = length;
        }

        /// <summary>
        /// Scans the list and returns indices where pattern is found
        /// </summary>
        public List<int> Recognize(List<SmartCandlestick> Losc)
        {
            List<int> result = new List<int>(Losc.Count / 4);

            for (int i = 0; i <= Losc.Count - patternLength; i++)
            {
                List<SmartCandlestick> subset = Losc.GetRange(i, patternLength);

                if (Match(subset))
                {
                    // Add index of LAST candlestick in pattern
                    result.Add(i + patternLength - 1);
                }
            }

            return result;
        }

        /// <summary>
        /// Checks if candlesticks match the pattern (override in derived classes)
        /// </summary>
        public virtual bool Match(List<SmartCandlestick> candlesticks)
        {
            return false;
        }
    }
}
