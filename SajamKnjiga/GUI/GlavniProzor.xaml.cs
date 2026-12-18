using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace GUI
{
    public partial class GlavniProzor : Window
    {
        public GlavniProzor()
        {
            InitializeComponent();
            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            PosetiociGrid.ItemsSource = App.Servis.PosetilacDAO.Prikaz_posetilaca();
            AutoriGrid.ItemsSource = App.Servis.AutorDAO.Prikaz_autora();
            KnjigeGrid.ItemsSource = App.Servis.KnjigaDAO.Prikaz_knjiga();
            
            
        }

        private void OtvoriPosetioce_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            PrikaziTab("Posetioci");
        }

        private void OtvoriKnjige_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            PrikaziTab("Knjige");
        }

        private void OtvoriAutore_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            PrikaziTab("Autori");
        }

        private void Zatvori_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            Close();
        }

        private void PrikaziTab(string naziv)
        {
            foreach (TabItem tab in GlavniTabControl.Items)
            {
                if (tab.Header as string == naziv)
                {
                    GlavniTabControl.SelectedItem = tab;
                    return;
                }
            }
        }
    }
}
