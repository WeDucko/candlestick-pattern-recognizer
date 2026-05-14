using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project3
{
    internal class Recognizer_Harami : Recognizer
    {
        public Recognizer_Harami() : base(2)
        {

        }
        public override bool Match(List<SmartCandlestick> candlesticks)
        {
            if (candlesticks.Count != 2)
                return false;

            SmartCandlestick c1 = candlesticks[0];
            SmartCandlestick c2 = candlesticks[1];

            return IsHarami(c1, c2);
        }
        private bool IsHarami(SmartCandlestick c1, SmartCandlestick c2)
        {
            // Second candle body is contained within first candle body (either direction)
            return ((c1.isBullish) && (c2.isBearish) && (c2.BodyHigh < c1.BodyHigh) && (c2.BodyLow > c1.BodyLow)) ||
                   ((c1.isBearish) && (c2.isBullish) && (c2.BodyHigh < c1.BodyHigh) && (c2.BodyLow > c1.BodyLow));
        }
    }
}
