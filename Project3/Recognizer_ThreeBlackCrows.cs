using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project3
{
    internal class Recognizer_ThreeBlackCrows : Recognizer
    {
        public Recognizer_ThreeBlackCrows() : base(3)
        {
        }
        public override bool Match(List<SmartCandlestick> candlesticks)
        {
            if (candlesticks.Count != 3)
                return false;
            SmartCandlestick c1 = candlesticks[0];
            SmartCandlestick c2 = candlesticks[1];
            SmartCandlestick c3 = candlesticks[2];
            return IsThreeBlackCrows(c1, c2, c3);
        }
        private bool IsThreeBlackCrows(SmartCandlestick c1, SmartCandlestick c2, SmartCandlestick c3)
        {
            // Three consecutive bearish candles with lower closes and opens
            return (c1.isBearish) && (c2.isBearish) && (c3.isBearish) &&
                   (c2.open < c1.open) && (c2.close < c1.close) &&
                   (c3.open < c2.open) && (c3.close < c2.close);
        }
    }
}
