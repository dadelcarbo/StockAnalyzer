using StockAnalyzer.StockData;
using StockAnalyzer.StockDrawing;
using StockAnalyzer.StockMath;
using StockAnalyzerSettings;
using System;
using System.Drawing;

namespace StockAnalyzer.StockClasses.StockViewableItems.StockIndicators
{
    public class StockIndicator_BBEX : StockIndicatorBandBase
    {        protected override void CalculateBandSeries(DataSerie stockSerie, out FloatSerie upperBand, out FloatSerie lowerBand, out FloatSerie middleBand, out FloatSerie signalSerie)
        {
            middleBand = stockSerie.GetIndicator(this.parameters[3] + "(" + (int)this.parameters[0] + ")").Series[0];
            signalSerie = stockSerie.GetIndicator($"EMA({(int)this.parameters[4]})").Series[0];
            upperBand = null;
            lowerBand = null;
            stockSerie.GetSerie(StockDataType.CLOSE).CalculateBBEX(middleBand, (int)this.parameters[0], (float)this.parameters[1], (float)this.parameters[2], ref upperBand, ref lowerBand);
        }
    }
}
