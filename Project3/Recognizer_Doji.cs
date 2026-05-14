using System;
using System.Collections.Generic;

namespace Project3
{
    /// <summary>
    /// Recognizes Doji pattern (very small body, market indecision)
    /// </summary>
    internal class Recognizer_Doji : Recognizer
    {
        public Recognizer_Doji() : base(1)
        {
        }

        public override bool Match(List<SmartCandlestick> candlesticks)
        {
            if (candlesticks.Count != 1)
                return false;

            SmartCandlestick c = candlesticks[0];
            return IsDoji(c);
        }

        private bool IsDoji(SmartCandlestick c)
        {
            // Body is less than 10% of total range
            return Math.Abs(c.open - c.close) < (c.high - c.low) * 0.1m;
        }
    }
}
