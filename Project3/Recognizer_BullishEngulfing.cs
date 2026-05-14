using System;
using System.Collections.Generic;

namespace Project3
{
    /// <summary>
    /// Recognizes Bullish Engulfing pattern (bearish → bullish reversal)
    /// </summary>
    internal class Recognizer_BullishEngulfing : Recognizer
    {
        public Recognizer_BullishEngulfing() : base(2)
        {
        }

        public override bool Match(List<SmartCandlestick> candlesticks)
        {
            if (candlesticks.Count != 2)
                return false;

            SmartCandlestick c1 = candlesticks[0];
            SmartCandlestick c2 = candlesticks[1];

            return IsEngulfing(c1, c2);
        }

        private bool IsEngulfing(SmartCandlestick c1, SmartCandlestick c2)
        {
            // Bearish candle followed by larger bullish candle
            return (c1.isBearish) && (c2.isBullish) && (c2.BodyHigh > c1.BodyHigh) && (c2.BodyLow < c1.BodyLow);
        }
    }
}
