using StockAnalyzer.StockClasses;
using StockAnalyzer.StockData;
using StockAnalyzer.StockData.DataProviders;
using StockAnalyzer.StockData.DataProviders.AbcBourse;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace StockAnalyzerApp.CustomControl.SplitDlg
{
    /// <summary>
    /// Interaction logic for StockSplitControl.xaml
    /// </summary>
    public partial class StockSplitControl : UserControl
    {
        StockSplitDlg parentDlg;
        public StockSplitControl(StockSplitDlg stockSplitDlg)
        {
            this.parentDlg = stockSplitDlg;
            InitializeComponent();
        }

        public DateTime SplitDate { get; set; } = DateTime.Today.AddDays(-7);
        public DateTime TrimDate { get; set; } = DateTime.Today.AddDays(-7);
        public float Before { get; set; } = 1f;
        public float After { get; set; } = 1f;

        public ObservableCollection<SplitViewModel> SplitList { get; } = new ObservableCollection<SplitViewModel>(StockSplit.Splits.Select(s => new SplitViewModel(s)));

        private void ApplySplitButton_Click(object sender, RoutedEventArgs e)
        {
            var dataProvider = DataProviderBase.GetDataProvider(MainFrameViewModel.Instance.Instrument.Provider);
            if (dataProvider == null) { return; }

            dataProvider.AddSplit(MainFrameViewModel.Instance.Instrument, this.SplitDate, Before, After);

            StockAnalyzerForm.MainFrame.ApplyTheme();

            this.parentDlg.Close();
        }
        private void SaveSplitButton_Click(object sender, RoutedEventArgs e)
        {
            StockSplit.Splits = SplitList.Select(s => s.Split).ToList();
            StockSplit.Save();
        }

        public bool AllProviderInstruments { get; set; }

        private void ApplyTrimButton_Click(object sender, RoutedEventArgs e)
        {
            this.Cursor = System.Windows.Input.Cursors.Wait;
            try
            {
                IEnumerable<StockInstrument> instruments;
                if (AllProviderInstruments)
                {
                    instruments = StockDictionary.Instruments.Values.Where(s => s.Provider == MainFrameViewModel.Instance.Instrument.Provider);
                }
                else
                {
                    instruments = new StockInstrument[] { MainFrameViewModel.Instance.Instrument };
                }
                var dataProvider = DataProviderBase.GetDataProvider(MainFrameViewModel.Instance.Instrument.Provider);

                Func<StockDailyValue, bool> keepPredicate;
                if (sender == this.trimBeforeBtn)
                    keepPredicate = v => v.DATE >= TrimDate;
                else
                    keepPredicate = v => v.DATE < TrimDate;

                foreach (var instrument in instruments)
                {
                    dataProvider.KeepOnlyBars(instrument, keepPredicate);
                }

                StockAnalyzerForm.MainFrame.ApplyTheme();

                this.parentDlg.Close();
            }
            finally
            {
                this.Cursor = System.Windows.Input.Cursors.Arrow;
            }
        }

        private void ApplyCleanAbcButton_Click(object sender, RoutedEventArgs e)
        {
            this.Cursor = System.Windows.Input.Cursors.Wait;
            try
            {
                var dataProvider = DataProviderBase.GetDataProvider(DataProvider.ABC) as AbcDataProvider;

                Func<StockDailyValue, bool> keepPredicate = v => v.DATE < TrimDate;

                foreach (var instrument in StockDictionary.Instruments.Values.Where(s => s.Provider == DataProvider.ABC))
                {
                    dataProvider.KeepOnlyBars(instrument, keepPredicate);
                }

                dataProvider.CleanAfter(this.TrimDate);

                StockAnalyzerForm.MainFrame.ApplyTheme();

                this.parentDlg.Close();
            }
            finally
            {
                this.Cursor = System.Windows.Input.Cursors.Arrow;
            }
        }

        private void ApplyRemoveAbcDuplicatesButton_Click(object sender, RoutedEventArgs e)
        {
            this.Cursor = System.Windows.Input.Cursors.Wait;
            try
            {
                var dataProvider = DataProviderBase.GetDataProvider(DataProvider.ABC) as AbcDataProvider;

                Func<StockDailyValue, bool> keepPredicate = v => v.DATE < TrimDate;

                foreach (var instrument in StockDictionary.Instruments.Values.Where(s => s.Provider == DataProvider.ABC))
                {
                    dataProvider.RemoveDuplicateBars(instrument);
                }

                StockAnalyzerForm.MainFrame.ApplyTheme();

                this.parentDlg.Close();
            }
            finally
            {
                this.Cursor = System.Windows.Input.Cursors.Arrow;
            }
        }
    }
}