using StockAnalyzer.StockMath;
using StockAnalyzer.StockData;
using System;
using System.Drawing;

namespace StockAnalyzer.StockClasses.StockViewableItems.StockAutoDrawings
{
    public class StockAutoDrawing_NEARCUPHANDLE : StockAutoDrawingBase
    {
        public override IndicatorDisplayTarget DisplayTarget => IndicatorDisplayTarget.PriceIndicator;
        public override bool RequiresVolumeData => false;

        public override string Definition => "Detect Near Cup and Handle patterns";

        public override string[] ParameterNames => new string[] { "Period", "Right HL", "Last Only", "NbADR" };

        public override Object[] ParameterDefaultValues => new Object[] { 12, true, true, 1.0f };

        public override ParamRange[] ParameterRanges => new ParamRange[] { new ParamRangeInt(2, 500), new ParamRangeBool(), new ParamRangeBool(), new ParamRangeFloat(1.0f, 5.0f) };

        public override string[] SerieNames => new string[] { };
        public override Pen[] SeriePens => seriePens ??= new Pen[] { };

        public override void ApplyTo(DataSerie stockSerie)
        {
            var period = (int)this.parameters[0];
            var rightHigherLow = (bool)this.parameters[1];
            var lastOnly = (bool)this.parameters[2];
            var nbAdr = (float)this.parameters[3];

            // Detecting events
            this.CreateEventSeries(stockSerie.Count);
            var brokenUpEvents = this.Events[Array.IndexOf(this.EventNames, "BrokenUp")];
            var athEvents = this.Events[Array.IndexOf(this.EventNames, "ATH")];

            var adr = stockSerie.GetIndicator($"ADR({15})").Series[0].CalculateEMA(15) * nbAdr;

            FloatSerie closeSerie = stockSerie.GetSerie(StockDataType.CLOSE);
            if (lastOnly)
            {
                for (int i = stockSerie.Count - 1; i > period; i--)
                {
                    var cupHandle = closeSerie.DetectNearCupHandle(i, period, rightHigherLow, adr[i]);
                    if (cupHandle != null)
                    {
                        brokenUpEvents[i] = true;
                        athEvents[i] = cupHandle.Point1.X == 0;
                        this.DrawingItems.Insert(0, cupHandle);
                        return;
                    }
                }
            }
            else
            {
                for (int i = period * 2; i < stockSerie.Count; i++)
                {
                    var cupHandle = closeSerie.DetectNearCupHandle(i, period, rightHigherLow, adr[i]);
                    if (cupHandle != null)
                    {
                        brokenUpEvents[i] = true;
                        athEvents[i] = cupHandle.Point1.X == 0;
                        this.DrawingItems.Insert(0, cupHandle);
                    }
                }
            }
        }

        static string[] eventNames = null;
        public override string[] EventNames
        {
            get
            {
                eventNames ??= new string[] { "BrokenUp", "ATH" };
                return eventNames;
            }
        }
        static readonly bool[] isEvent = new bool[] { true, true };
        public override bool[] IsEvent => isEvent;
    }
}