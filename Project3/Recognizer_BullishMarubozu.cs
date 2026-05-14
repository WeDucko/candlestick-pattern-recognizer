using System;
using System.Collections.Generic;

namespace Project3
{
    /// <summary>
    /// Recognizes Bullish Marubozu pattern (no shadows, bullish)
    /// </summary>
    internal class Recognizer_BullishMarubozu : Recognizer
    {
        public Recognizer_BullishMarubozu() : base(1)
        {
        }

        public override bool Match(List<SmartCandlestick> candlesticks)
        {
            if (candlesticks.Count != 1)
                return false;

            SmartCandlestick sc = candlesticks[0];
            if (sc == null) return false;

            return IsBullishMarubozu(sc);
        }

        private bool IsBullishMarubozu(SmartCandlestick sc)
        {
            // No shadows AND bullish
            return (sc.range == sc.BodyRange) && sc.isBullish;
        }
    }
}
