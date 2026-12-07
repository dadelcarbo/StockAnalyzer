using StockAnalyzer.StockData;
using StockAnalyzer.StockMath;
using StockAnalyzerSettings;
using System;

namespace StockAnalyzer.StockClasses.StockViewableItems.StockIndicators
{
    public class StockIndicator_ATRBAND : StockIndicatorBandBase
    {
        public override string Definition => "Band made of a moving average and border based on adding ATR";
        public override string[] ParameterNames => new string[] { "Period", "ATRPeriod", "NbUpDev", "NbDownDev", "MAType", "SignalPeriod" };
        public override Object[] ParameterDefaultValues => new Object[] { 35, 15, 2.0f, -2.0f, "EMA", 3 };

        public override ParamRange[] ParameterRanges => new ParamRange[]
                {
                new ParamRangeInt(1, 500),
                new ParamRangeInt(1, 500),
                new ParamRangeFloat(-5.0f, 20.0f),
                new ParamRangeFloat(-20.0f, 5.0f),
                new ParamRangeMA(),
                new ParamRangeInt(1, 500)
                };

        protected override void CalculateBandSeries(DataSerie stockSerie, out FloatSerie upperBand, out FloatSerie lowerBand, out FloatSerie middleBand, out FloatSerie signalSerie)
        {
            var period = (int)this.parameters[0];
            var atrPeriod = (int)this.parameters[1];
            middleBand = stockSerie.GetIndicator(this.parameters[4] + "(" + period + ")").Series[0];
            var atr = stockSerie.GetIndicator("ATR(" + atrPeriod + ")").Series[0];
            upperBand = middleBand + (float)this.parameters[2] * atr;
            lowerBand = middleBand + (float)this.parameters[3] * atr;
            signalSerie = stockSerie.GetIndicator($"EMA({(int)this.parameters[5]})").Series[0];
        }
    }
}
