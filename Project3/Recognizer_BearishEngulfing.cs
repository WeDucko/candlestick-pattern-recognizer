using System;
using System.Collections.Generic;

namespace Project3
{
    /// <summary>
    /// Recognizes Bearish Engulfing pattern (bullish → bearish reversal)
    /// </summary>
    internal class Recognizer_BearishEngulfing : Recognizer
    {
        public Recognizer_BearishEngulfing() : base(2)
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
            // Bullish candle followed by larger bearish candle
            return (c1.isBullish) && (c2.isBearish) && (c2.BodyHigh > c1.BodyHigh) && (c2.BodyLow < c1.BodyLow);
        }
    }
}
