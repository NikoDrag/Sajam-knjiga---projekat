using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace GUI.Controls
{
    public partial class StatusnaTraka : UserControl
    {
        private readonly DispatcherTimer sat = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        private TabControl? tabovi;

        public StatusnaTraka()
        {
            InitializeComponent();
            sat.Tick += (s, e) => OsveziVreme();
            Loaded += StatusnaTraka_Loaded;
            Unloaded += (s, e) => sat.Stop();
        }

        private void StatusnaTraka_Loaded(object sender, RoutedEventArgs e)
        {
            OsveziVreme();
            sat.Start();

            if (tabovi == null)
            {
                tabovi = Window.GetWindow(this)?.FindName("GlavniTabControl") as TabControl;
                if (tabovi != null)
                {
                    tabovi.SelectionChanged += Tabovi_SelectionChanged;
                }
            }
            OsveziNaslov();
        }

        private void Tabovi_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.OriginalSource == tabovi)
            {
                OsveziNaslov();
            }
        }

        private void OsveziNaslov()
        {
            string? tab = (tabovi?.SelectedItem as TabItem)?.Header as string;
            NaslovTekst.Text = string.IsNullOrEmpty(tab) ? "Sajam knjiga" : "Sajam knjiga - " + tab;
        }

        private void OsveziVreme()
        {
            VremeTekst.Text = DateTime.Now.ToString("HH:mm dd.MM.yyyy.", CultureInfo.InvariantCulture);
        }
    }
}
