using StockAnalyzer.StockData;
using StockAnalyzer.StockMath;
using StockAnalyzerSettings;
using System;
using System.Drawing;

namespace StockAnalyzer.StockClasses.StockViewableItems.StockIndicators
{
    public class StockIndicator_ZSCORE : StockIndicatorBase
    {
        public override string Definition => "Displays the Z-Score of the stock price.\n\r Z-Score is a measure of how many standard deviations a signal is from the mean";
        public override IndicatorDisplayTarget DisplayTarget => IndicatorDisplayTarget.NonRangedIndicator;
        public override string[] ParameterNames => new string[] { "Period", "MAType", "SignalPeriod" };

        public override Object[] ParameterDefaultValues => new Object[] { 35, "MA", 1 };
        public override ParamRange[] ParameterRanges => new ParamRange[] {
            new ParamRangeInt(1, 500),
            new ParamRangeMA(),
            new ParamRangeInt(0, 500) };

        public override string[] SerieNames => new string[] { $"ZSCORE({parameters[0]},{parameters[1]},{parameters[2]})" };

        public override Pen[] SeriePens => seriePens ??= new Pen[] { ColorManager.GetPen("Indicator.Main") };

        public override HLine[] HorizontalLines => lines ??= new HLine[] { new HLine(0, new Pen(Color.Gray)) };

        public override void ApplyTo(DataSerie stockSerie)
        {
            var period = (int)this.parameters[0];
            var smoothingPeriod = (int)this.parameters[2];

            var maSerie = stockSerie.GetIndicator(this.parameters[1] + "(" + (int)this.parameters[0] + ")").Series[0];

            var closeSerie = stockSerie.GetSerie(StockDataType.CLOSE);
            var smoothedSerie = closeSerie.CalculateEMA(smoothingPeriod);

            var stdevSerie = closeSerie.CalculateStdev(maSerie, period);

            var zscoreSerie = new FloatSerie(stockSerie.Count, this.SerieNames[0]);
            for (int i = period; i < stockSerie.Count; i++)
            {
                if (stdevSerie[i] >= -0.00001f && stdevSerie[i] <= 0.00001f)
                {
                    zscoreSerie[i] = 0;
                }
                else
                {
                    zscoreSerie[i] = (smoothedSerie[i] - maSerie[i]) / stdevSerie[i];
                }
            }

            this.series[0] = zscoreSerie;
            this.Series[0].Name = this.Name;

            // Detecting events
            this.CreateEventSeries(stockSerie.Count);
        }

        static readonly string[] eventNames = new string[] { "Top", "Bottom", "TurnedPositive", "TurnedNegative", "Bullish", "Bearish", "FirstHighInBull", "FirstLowInBear" };
        public override string[] EventNames => eventNames;
        static readonly bool[] isEvent = new bool[] { true, true, true, true, false, false };
        public override bool[] IsEvent => isEvent;
    }
}