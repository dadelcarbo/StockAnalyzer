using StockAnalyzer.StockMath;

namespace StockAnalyzer.StockAgent.Agents
{
    public class BBSignalReboundAgent : StockAgentBase
    {

        [StockAgentParam(15, 275, 5)]
        public int Period { get; set; } = 35;

        [StockAgentParam(0.0f, 4.0f, 0.5f)]
        public float UpWidth { get; set; } = 0.5f;

        [StockAgentParam(-0.5f, 4.0f, 0.5f)]
        public float DownWidth { get; set; } = -0.5f;

        [StockAgentParam(1, 12, 1)]
        public int SignalPeriod { get; set; } = 6;

        public override string Description => "Buy with Trail based on BB Signal";
        public override string DisplayIndicator => $"TRAILSTOP|TRAILBBSIGNAL({Period},{UpWidth},{DownWidth},EMA,{SignalPeriod})";

        BoolSerie isBearishEvents;

        protected override bool Init()
        {
            if (DataSerie.Count < Period)
                return false;

            isBearishEvents = DataSerie.GetTrailStop($"TRAILBBSIGNAL({Period},{UpWidth},{DownWidth},EMA,{SignalPeriod})").GetEvents("Bearish");

            return isBearishEvents != null;
        }

        protected override TradeAction TryToOpenPosition(int index, out float stopLoss)
        {
            stopLoss = 0f;
            if (isBearishEvents[index])
            {
                return TradeAction.Buy;
            }
            return TradeAction.Nothing;
        }

        protected override TradeAction TryToClosePosition(int index)
        {
            if (!isBearishEvents[index])
            {
                return TradeAction.Sell;
            }
            return TradeAction.Nothing;
        }
    }
}
