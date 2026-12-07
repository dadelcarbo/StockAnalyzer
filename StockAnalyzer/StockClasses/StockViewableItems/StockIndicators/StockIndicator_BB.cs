using StockAnalyzer.StockData;
using StockAnalyzer.StockData.DataProviders.Yahoo;
using StockAnalyzer.StockDrawing;
using StockAnalyzer.StockMath;
using StockAnalyzerSettings;
using System;
using System.Drawing;

namespace StockAnalyzer.StockClasses.StockViewableItems.StockIndicators
{
    public class StockIndicator_BB : StockIndicatorBandBase
    {

        public override Area[] Areas => areas ??= new Area[] {
            new Area { Name = "Band", Color = ColorManager.GetColor("Indicator.Band.Fill"), Visibility = true },
            new Area {Name="Bull", Color = ColorManager.GetColor("Indicator.Fill.Bull"), Visibility = false },
            new Area {Name="Bear", Color = ColorManager.GetColor("Indicator.Fill.Bear"), Visibility = false }
        };

        protected override void CalculateBandSeries(DataSerie stockSerie, out FloatSerie upperBand, out FloatSerie lowerBand, out FloatSerie middleBand, out FloatSerie signalSerie)
        {
            middleBand = stockSerie.GetIndicator(this.parameters[3] + "(" + (int)this.parameters[0] + ")").Series[0];
            signalSerie = stockSerie.GetIndicator($"EMA({(int)this.parameters[4]})").Series[0];
            upperBand = null;
            lowerBand = null;
            stockSerie.GetSerie(StockDataType.CLOSE).CalculateBB(middleBand, (int)this.parameters[0], (float)this.parameters[1], (float)this.parameters[2], ref upperBand, ref lowerBand);
        }

        protected override void OnSignalAbove(int index, FloatSerie signalSerie, FloatSerie upperBand)
        {
            this.Areas[1].UpLine[index] = signalSerie[index];
            this.Areas[1].DownLine[index] = upperBand[index];
        }

        protected override void OnSignalBelow(int index, FloatSerie signalSerie, FloatSerie lowerBand)
        {
            this.Areas[2].UpLine[index] = lowerBand[index];
            this.Areas[2].DownLine[index] = signalSerie[index];
        }
    }
}
