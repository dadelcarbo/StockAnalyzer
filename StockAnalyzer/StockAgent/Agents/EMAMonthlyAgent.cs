using StockAnalyzer.StockClasses;
using StockAnalyzer.StockMath;
using System;

namespace StockAnalyzer.StockAgent.Agents
{
    public class EMAMonthlyAgent : StockAgentBase
    {
        public EMAMonthlyAgent()
        {
            Period = 13;
        }

        [StockAgentParam(10, 40, 5)]
        public int Period { get; set; }

        public override string Description => "Buy when CLOSE is above EMA, do the check only on the first day of the month";

        public override string DisplayIndicator => $"INDICATOR|EMA({Period})";

        FloatSerie bodyLowSerie;
        FloatSerie emaSerie;
        DateTime[] dates;
        protected override bool Init()
        {
            if (DataSerie.Count < Period)
                return false;

            dates = DataSerie.DateSerie;
            emaSerie = DataSerie.GetIndicator($"EMA({Period})").Series[0];
            bodyLowSerie = DataSerie.GetSerie(StockDataType.BODYLOW);

            return true;
        }

        protected override TradeAction TryToOpenPosition(int index, out float stopLoss)
        {
            stopLoss = 0f;
            if (dates[index - 1].Month != dates[index].Month && bodyLowSerie[index] > emaSerie[index])
            {
                return TradeAction.Buy;
            }
            return TradeAction.Nothing;
        }

        protected override TradeAction TryToClosePosition(int index)
        {
            if (dates[index - 1].Month != dates[index].Month && closeSerie[index] < emaSerie[index])
            {
                return TradeAction.Sell;
            }
            return TradeAction.Nothing;
        }
    }
}
