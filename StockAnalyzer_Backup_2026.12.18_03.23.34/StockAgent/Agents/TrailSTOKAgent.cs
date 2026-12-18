using StockAnalyzer.StockClasses.StockViewableItems.StockTrailStops;
using StockAnalyzer.StockMath;
using System;

namespace StockAnalyzer.StockAgent.Agents
{
    public class TrailSTOKAgent : StockAgentBase
    {
        public TrailSTOKAgent()
        {
            Period = 13;
            Threeshold = 2;
        }

        [StockAgentParam(5, 80, 5)]
        public int Period { get; set; }

        [StockAgentParam(0f, 1f, 0.1f)]
        public float Threeshold { get; set; }

        public override string Description => "Buy with TrailSTOK Stop";

        public override string DisplayIndicator => $"TRAILSTOP|TRAILSTOK({Period},{Threeshold})";

        IStockTrailStop trailStop;
        BoolSerie bullEvents;
        BoolSerie bearEvents;
        protected override bool Init()
        {
            if (DataSerie.Count <= Period)
                return false;
            trailStop = DataSerie.GetTrailStop($"TRAILSTOK({Period},{Threeshold})");
            bullEvents = trailStop.Events[Array.IndexOf(trailStop.EventNames, "BrokenUp")];
            bearEvents = trailStop.Events[Array.IndexOf(trailStop.EventNames, "BrokenDown")];
            return bullEvents != null && bearEvents != null;
        }

        protected override TradeAction TryToOpenPosition(int index, out float stopLoss)
        {
            stopLoss = 0f;

            if (bullEvents[index])
            {
                return TradeAction.Buy;
            }
            return TradeAction.Nothing;
        }

        protected override TradeAction TryToClosePosition(int index)
        {
            if (bearEvents[index])
            {
                return TradeAction.Sell;
            }
            return TradeAction.Nothing;
        }
    }
}
