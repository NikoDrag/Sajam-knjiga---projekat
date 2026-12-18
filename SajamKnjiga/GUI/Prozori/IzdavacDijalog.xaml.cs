using System.Linq;
using System.Windows;
using Core.Models;

namespace GUI.Prozori
{
    public partial class IzdavacDijalog : Window
    {
        private readonly Izdavac? postojeci;

        public Izdavac? Rezultat { get; private set; }

        public IzdavacDijalog(Izdavac? postojeci = null)
        {
            InitializeComponent();
            this.postojeci = postojeci;
            SefBox.ItemsSource = App.Servis.AutorDAO.Prikaz_autora()
                .Where(a => a.Godine_iskustva >= 5)
                .ToList();

            if (postojeci == null)
            {
                Title = "Novi izdavač";
                return;
            }

            Title = "Izmena izdavača";
            SifraBox.Text = postojeci.Sifra;
            SifraBox.IsEnabled = false;
            NazivBox.Text = postojeci.Naziv;
            if (postojeci.Sef_izdavaca != null)
            {
                SefBox.SelectedItem = SefBox.Items.Cast<Autor>()
                    .FirstOrDefault(a => a.Broj_licne_karte == postojeci.Sef_izdavaca.Broj_licne_karte);
            }
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            string sifra = SifraBox.Text.Trim();
            string naziv = NazivBox.Text.Trim();

            if (sifra == "" || naziv == "")
            {
                MessageBox.Show("Šifra i naziv su obavezni.", Title, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (postojeci == null && App.Servis.IzdavacDAO.Pronadji_izdavaca(sifra) != null)
            {
                MessageBox.Show("Izdavač sa tom šifrom već postoji.", Title, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Rezultat = new Izdavac(sifra, naziv, (SefBox.SelectedItem as Autor)!);
            DialogResult = true;
        }
    }
}
