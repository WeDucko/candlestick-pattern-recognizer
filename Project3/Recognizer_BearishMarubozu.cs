using System;
using System.Collections.Generic;

namespace Project3
{
    /// <summary>
    /// Recognizes Bearish Marubozu pattern (no shadows, bearish)
    /// </summary>
    internal class Recognizer_BearishMarubozu : Recognizer
    {
        public Recognizer_BearishMarubozu() : base(1)
        {
        }

        public override bool Match(List<SmartCandlestick> candlesticks)
        {
            if (candlesticks.Count != 1)
                return false;

            SmartCandlestick sc = candlesticks[0];
            if (sc == null) return false;

            return IsBearishMarubozu(sc);
        }

        private bool IsBearishMarubozu(SmartCandlestick sc)
        {
            // No shadows AND bearish
            return (sc.range == sc.BodyRange) && sc.isBearish;
        }
    }
}
