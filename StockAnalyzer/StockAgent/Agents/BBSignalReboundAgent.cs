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
        public override string DisplayIndicator => $"INDICATOR|BBEX({Period},{UpWidth},{DownWidth},EMA,{SignalPeriod})";

        FloatSerie lowerBand;
        FloatSerie signal;

        protected override bool Init()
        {
            if (DataSerie.Count < Period)
                return false;

            var bands = DataSerie.GetIndicator($"BBEX({Period},{UpWidth},{DownWidth},EMA,{SignalPeriod})");
            lowerBand = bands.Series[1];
            signal = bands.Series[3];

            return true;
        }

        protected override TradeAction TryToOpenPosition(int index, out float stopLoss)
        {
            stopLoss = 0f;
            if (signal[index - 1] < lowerBand[index - 1] && signal[index] >= lowerBand[index])
            {
                // Calculate stop loss based on the lowest low of the last x periods
                stopLoss = this.lowSerie.GetMin(index - 6, index);
                return TradeAction.Buy;
            }
            return TradeAction.Nothing;
        }

        protected override TradeAction TryToClosePosition(int index)
        {
            if (signal[index] <= lowerBand[index])
            {
                return TradeAction.Sell;
            }
            return TradeAction.Nothing;
        }
    }
}
