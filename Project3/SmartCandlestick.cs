using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace Project3
{
    public class SmartCandlestick : Candlestick
    {
        // Additional properties for technical analysis
        public decimal range { get; set; }
        public decimal BodyHigh { get; set; }
        public decimal BodyLow { get; set; }
        public decimal BodyRange { get; set; }
        public decimal upperTail { get; set; }
        public decimal lowerTail { get; set; }
        public bool isBullish { get; set; }
        public bool isBearish { get; set; }
        //Default Constructor
        public SmartCandlestick() : base() 
        { 
            ComputeProperties();
        }
        public SmartCandlestick(DateTime date, decimal open, decimal high, decimal low, decimal close, ulong volume): base(date, open, high, low, close, volume)
        {
            ComputeProperties();
        }
        //Constructor that takes a Candlestick and computes the additional properties
        public SmartCandlestick(Candlestick source) : base(source)
        {
            ComputeProperties(); 
        }
        //Copy Constructor
        public SmartCandlestick(SmartCandlestick source) : base(source)
        {
            ComputeProperties();
        }
        //String Constructor
        public SmartCandlestick(string s) : base(s)
        {
            ComputeProperties();

        }
        private void ComputeProperties()
        {
            range = high - low;
            BodyHigh = Math.Max(open, close);
            BodyLow = Math.Min(open, close);
            BodyRange = BodyHigh - BodyLow;
            upperTail = high - BodyHigh;
            lowerTail = low - BodyLow;
            isBullish = close > open;
            isBearish = close < open;
        }
    }
}
