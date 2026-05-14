using System;
using System.Collections.Generic;

namespace Project3
{
    /// <summary>
    /// Recognizes Marubozu pattern (no shadows)
    /// </summary>
    internal class Recognizer_Marubozu : Recognizer
    {
        public Recognizer_Marubozu() : base(1)
        {
        }

        public override bool Match(List<SmartCandlestick> candlesticks)
        {
            if (candlesticks.Count != 1)
                return false;

            SmartCandlestick sc = candlesticks[0];
            if (sc == null) return false;

            return IsMarubozu(sc);
        }

        private bool IsMarubozu(SmartCandlestick sc)
        {
            // Marubozu has no shadows (range equals body)
            return (sc.range == sc.BodyRange);
        }
    }
}
