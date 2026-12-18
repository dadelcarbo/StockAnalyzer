using StockAnalyzer.StockClasses.StockViewableItems.StockTrailStops;
using StockAnalyzer.StockMath;
using System;

namespace StockAnalyzer.StockAgent.Agents
{
    public class ATRStopReentryAgent : StockAgentBase
    {
        public ATRStopReentryAgent()
        {
            Period = 12;
            Width = 2.0f;
        }

        [StockAgentParam(5, 80, 5)]
        public int Period { get; set; }

        [StockAgentParam(0.5f, 4.0f, 0.5f)]
        public float Width { get; set; }


        public override string Description => "Buy according to TrailATR on re-entry signal";

        public override string DisplayIndicator => $"TRAILSTOP|TRAILATR(50,14,{Width},{-Width},EMA,{Period}";

        IStockTrailStop trailStop;
        BoolSerie bullEvents;
        BoolSerie bearEvents;
        protected override bool Init()
        {
            if (DataSerie.Count < Period)
                return false;
            trailStop = DataSerie.GetTrailStop($"TRAILATR(50,14,{Width},{-Width},EMA,{Period})");
            bullEvents = trailStop.Events[Array.IndexOf(trailStop.EventNames, "Long Reentry")];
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
