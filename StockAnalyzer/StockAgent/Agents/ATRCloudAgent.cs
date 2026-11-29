using StockAnalyzer.StockData;
using StockAnalyzer.StockMath;
using System;

namespace StockAnalyzer.StockAgent.Agents
{
    public class ATRCloudAgent : StockAgentBase
    {
        public ATRCloudAgent()
        {
            Period = 12;
            Width = 2.0f;
        }

        [StockAgentParam(35, 35, 5)]
        public int Period { get; set; }

        [StockAgentParam(3f, 3f, 0.5f)]
        public float Width { get; set; }

        public override string Description => "Buy when closing above ATR band and sell when closing below ATR band";
        public override string DisplayIndicator => $"CLOUD|ATR({Period},{Period},{Width},{-Width},EMA)";

        BoolSerie bullEvents;
        BoolSerie bearEvents;
        protected override bool Init()
        {
            if (DataSerie.Count < Period)
                return false;

            var cloud = DataSerie.GetCloud($"ATR({Period},{Period},{Width},{-Width},EMA)");
            bullEvents = cloud.Events[Array.IndexOf(cloud.EventNames, "CloudUp")];
            bearEvents = cloud.Events[Array.IndexOf(cloud.EventNames, "CloudDown")];
            return bullEvents != null && bearEvents != null;
        }

        protected override TradeAction TryToOpenPosition(int index, out float stopLoss)
        {
            stopLoss = 0;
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
