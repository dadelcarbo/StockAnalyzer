using StockAnalyzer.StockData;
using StockAnalyzer.StockDrawing;
using StockAnalyzer.StockMath;
using StockAnalyzerSettings;
using System;
using System.Drawing;

namespace StockAnalyzer.StockClasses.StockViewableItems.StockIndicators
{
    public abstract class StockIndicatorBandBase : StockIndicatorBase
    {
        static readonly string[] eventNames = new string[] {
            "SignalCrossAbove", "SignalAbove",
            "SignalCrossBelow", "SignalBelow"
        };
        static readonly bool[] isEvent = new bool[] { true, false, true, false };

        public override string[] ParameterNames => new string[] { "Period", "NbUpDev", "NbDownDev", "MAType", "SignalPeriod" };
        public override Object[] ParameterDefaultValues => new Object[] { 35, 2.0f, -2.0f, "EMA", 3 };
        public override ParamRange[] ParameterRanges => new ParamRange[]
        {
            new ParamRangeInt(1, 500),
            new ParamRangeFloat(-5.0f, 20.0f),
            new ParamRangeFloat(-20.0f, 5.0f),
            new ParamRangeMA(),
            new ParamRangeInt(1, 500)
        };

        public override IndicatorDisplayTarget DisplayTarget => IndicatorDisplayTarget.PriceIndicator;

        public override string[] SerieNames => new string[] { "UpperBand", "LowerBand", this.parameters[3] + "(" + (int)this.parameters[0] + ")", "Signal" };

        public override Pen[] SeriePens => seriePens ??= new Pen[] {
            ColorManager.GetPen("Indicator.Band.Up"),
            ColorManager.GetPen("Indicator.Band.Down"),
            ColorManager.GetPen("Indicator.Band.Mid"),
            ColorManager.GetPen("Indicator.Band.Signal")
        };

        public override Area[] Areas => areas ??= new Area[] {
            new Area { Color = ColorManager.GetColor("Indicator.Band.Fill") }
        };

        public override string[] EventNames => eventNames;
        public override bool[] IsEvent => isEvent;

        public sealed override void ApplyTo(DataSerie stockSerie)
        {
            CalculateBandSeries(stockSerie, out FloatSerie upperBand, out FloatSerie lowerBand, out FloatSerie middleBand, out FloatSerie signalSerie);

            this.series[0] = upperBand;
            this.Series[0].Name = this.SerieNames[0];
            this.series[1] = lowerBand;
            this.Series[1].Name = this.SerieNames[1];
            this.series[2] = middleBand;
            this.Series[2].Name = this.SerieNames[2];
            this.series[3] = signalSerie;
            this.Series[3].Name = signalSerie.Name;

            this.Areas[0].UpLine = upperBand;
            this.Areas[0].DownLine = lowerBand;
            for (int areaIndex = 1; areaIndex < this.Areas.Length; areaIndex++)
            {
                this.Areas[areaIndex].UpLine = new FloatSerie(stockSerie.Count, float.NaN);
                this.Areas[areaIndex].DownLine = new FloatSerie(stockSerie.Count, float.NaN);
            }

            this.CreateEventSeries(stockSerie.Count);
            for (int i = 1; i < upperBand.Count; i++)
            {
                if (signalSerie[i] > upperBand[i])
                {
                    this.Events[1][i] = true;
                    this.Events[0][i] = !this.Events[1][i - 1];
                    OnSignalAbove(i, signalSerie, upperBand);
                }
                else if (signalSerie[i] < lowerBand[i])
                {
                    this.Events[3][i] = true;
                    this.Events[2][i] = !this.Events[3][i - 1];
                    OnSignalBelow(i, signalSerie, lowerBand);
                }
            }
        }

        protected abstract void CalculateBandSeries(DataSerie stockSerie, out FloatSerie upperBand, out FloatSerie lowerBand, out FloatSerie middleBand, out FloatSerie signalSerie);

        protected virtual void OnSignalAbove(int index, FloatSerie signalSerie, FloatSerie upperBand)
        {
        }

        protected virtual void OnSignalBelow(int index, FloatSerie signalSerie, FloatSerie lowerBand)
        {
        }
    }
}
