using System.Windows;
using System.Windows.Input;
using Core.Models;

namespace GUI.Prozori
{
    public partial class IzdavaciProzor : Window
    {
        public IzdavaciProzor()
        {
            InitializeComponent();
            IzdavaciGrid.ItemsSource = App.Servis.IzdavacDAO.Prikaz_izdavaca();
        }

        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {
            IzdavacDijalog dijalog = new IzdavacDijalog();
            dijalog.Owner = this;
            if (dijalog.ShowDialog() == true && dijalog.Rezultat != null)
            {
                App.Servis.IzdavacDAO.Dodavanje_izdavaca(dijalog.Rezultat);
                IzdavaciGrid.Items.Refresh();
            }
        }

        private void Izmeni_Click(object sender, RoutedEventArgs e)
        {
            if (IzdavaciGrid.SelectedItem is not Izdavac izabrani)
            {
                MessageBox.Show("Izaberite izdavača u tabeli.", Title, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            IzdavacDijalog dijalog = new IzdavacDijalog(izabrani);
            dijalog.Owner = this;
            if (dijalog.ShowDialog() == true && dijalog.Rezultat != null)
            {
                App.Servis.IzdavacDAO.Izmena_izdavaca(dijalog.Rezultat);
                IzdavaciGrid.Items.Refresh();
            }
        }

        private void Obrisi_Click(object sender, RoutedEventArgs e)
        {
            if (IzdavaciGrid.SelectedItem is not Izdavac izabrani)
            {
                MessageBox.Show("Izaberite izdavača u tabeli.", Title, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            MessageBoxResult odgovor = MessageBox.Show("Da li ste sigurni da želite da obrišete izdavača " + izabrani.Naziv + "?",
                Title, MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);
            if (odgovor != MessageBoxResult.Yes)
            {
                return;
            }
            if (!App.Servis.Obrisi_izdavaca(izabrani.Sifra, out string poruka))
            {
                MessageBox.Show(poruka, Title, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            IzdavaciGrid.Items.Refresh();
        }

        private void IzdavaciGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            Izmeni_Click(sender, e);
        }
    }
}
