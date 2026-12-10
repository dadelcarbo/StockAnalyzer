using StockAnalyzer.StockClasses;
using StockAnalyzer.StockData;

namespace StockAnalyzerApp.CustomControl.SplitDlg
{
    public class SplitViewModel
    {
        public StockSplit Split { get; }
        public StockInstrument Instrument { get; }

        public SplitViewModel(StockSplit split)
        {
            this.Split = split;
            this.Instrument = StockDictionary.GetInstrument(split.Instrument);
        }
    }
}
