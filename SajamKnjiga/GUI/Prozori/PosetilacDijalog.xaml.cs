using System;
using System.Windows;
using Core.Models;

namespace GUI.Prozori
{
    public partial class PosetilacDijalog : Window
    {
        private readonly Posetilac? postojeci;

        public Posetilac? Rezultat { get; private set; }

        public PosetilacDijalog(Posetilac? postojeci = null)
        {
            InitializeComponent();
            this.postojeci = postojeci;
            StatusBox.ItemsSource = Enum.GetValues(typeof(Status_posetioca));
            StatusBox.SelectedItem = Status_posetioca.Redovan;

            if (postojeci == null)
            {
                Title = "Novi posetilac";
                return;
            }

            Title = "Izmena posetioca";
            KartaBox.Text = postojeci.Broj_clanske_karte;
            KartaBox.IsEnabled = false;
            ImeBox.Text = postojeci.Ime;
            PrezimeBox.Text = postojeci.Prezime;
            if (postojeci.Datum_rodjenja != DateTime.MinValue)
            {
                DatumPicker.SelectedDate = postojeci.Datum_rodjenja;
            }
            if (postojeci.Adresa != null)
            {
                UlicaBox.Text = postojeci.Adresa.Ulica;
                BrojBox.Text = postojeci.Adresa.Broj;
                GradBox.Text = postojeci.Adresa.Grad;
                DrzavaBox.Text = postojeci.Adresa.Drzava;
            }
            TelefonBox.Text = postojeci.Kontakt_telefon;
            EmailBox.Text = postojeci.Email;
            GodinaBox.Text = postojeci.Trenutna_godina_clanstva.ToString();
            StatusBox.SelectedItem = postojeci.Status_Posetioca;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            string karta = KartaBox.Text.Trim();
            string ime = ImeBox.Text.Trim();
            string prezime = PrezimeBox.Text.Trim();

            if (karta == "" || ime == "" || prezime == "")
            {
                Greska("Broj članske karte, ime i prezime su obavezni.");
                return;
            }
            if (postojeci == null && App.Servis.PosetilacDAO.Pronadji_posetioca(karta) != null)
            {
                Greska("Posetilac sa tim brojem članske karte već postoji.");
                return;
            }
            if (DatumPicker.SelectedDate == null || DatumPicker.SelectedDate.Value > DateTime.Today)
            {
                Greska("Unesite ispravan datum rođenja.");
                return;
            }
            string email = EmailBox.Text.Trim();
            if (email != "" && !email.Contains('@'))
            {
                Greska("Email nije ispravan.");
                return;
            }
            if (!int.TryParse(GodinaBox.Text.Trim(), out int godina) || godina < 1)
            {
                Greska("Godina članstva mora biti ceo broj veći od 0.");
                return;
            }

            Adresa adresa = new Adresa(UlicaBox.Text.Trim(), BrojBox.Text.Trim(),
                GradBox.Text.Trim(), DrzavaBox.Text.Trim());

            Rezultat = new Posetilac(ime, prezime, DatumPicker.SelectedDate.Value, adresa,
                TelefonBox.Text.Trim(), email, karta, godina,
                (Status_posetioca)StatusBox.SelectedItem,
                postojeci?.Prosecna_ocena_recenzija ?? 0);

            DialogResult = true;
        }

        private void Greska(string poruka)
        {
            MessageBox.Show(poruka, Title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
