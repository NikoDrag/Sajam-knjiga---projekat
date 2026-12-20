using System;
using System.Windows;
using Core.Models;
using System.Windows.Controls;

namespace GUI.Prozori
{
    public partial class PosetilacDijalog : Window
    {
        private readonly Posetilac postojeci;

        public Posetilac Rezultat { get; private set; }

        public PosetilacDijalog(Posetilac postojeci = null)
        {
            InitializeComponent();
            this.postojeci = postojeci;
            PoveziProveru();
            StatusBox.ItemsSource = Enum.GetValues(typeof(Status_posetioca));
            StatusBox.SelectedItem = Status_posetioca.Redovan;

            if (postojeci == null)
            {
                Title = "Novi posetilac";
                KupljeneTab.Visibility = Visibility.Collapsed;
                ZeljeTab.Visibility = Visibility.Collapsed;
                OsveziDugme();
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
            OsveziDugme();
        }

        private void PoveziProveru()
        {
            TextBox[] polja = { KartaBox, ImeBox, PrezimeBox, UlicaBox, BrojBox,
                        GradBox, DrzavaBox, TelefonBox, EmailBox, GodinaBox };
            foreach (TextBox polje in polja)
            {
                polje.TextChanged += (s, e) => OsveziDugme();
            }
            DatumPicker.SelectedDateChanged += (s, e) => OsveziDugme();
            StatusBox.SelectionChanged += (s, e) => OsveziDugme();
        }

        private void OsveziDugme()
        {
            string greska = NadjiGresku();
            PotvrdiDugme.IsEnabled = greska == null;
            PotvrdiDugme.ToolTip = greska;
        }

        private string NadjiGresku()
        {
            string karta = KartaBox.Text.Trim();
            if (karta == "")
            {
                return "Unesite broj članske karte.";
            }

            if (postojeci == null && App.Servis.PosetilacDAO.Pronadji_posetioca(karta) != null)
            {
                return "Posetilac sa tim brojem članske karte već postoji.";
            }

            if (ImeBox.Text.Trim() == "")
            {
                return "Unesite ime.";
            }

            if (PrezimeBox.Text.Trim() == "")
            {
                return "Unesite prezime.";
            }

            if (DatumPicker.SelectedDate == null || DatumPicker.SelectedDate.Value > DateTime.Today)
            {
                return "Unesite ispravan datum rođenja.";
            }

            if (UlicaBox.Text.Trim() == "" || BrojBox.Text.Trim() == ""
                || GradBox.Text.Trim() == "" || DrzavaBox.Text.Trim() == "")
            {
                return "Unesite kompletnu adresu (ulica, broj, grad, država).";
            }

            if (TelefonBox.Text.Trim() == "")
            {
                return "Unesite telefon.";
            }

            if (!EmailBox.Text.Trim().Contains('@'))
            {
                return "Email nije ispravan.";
            }

            if (!int.TryParse(GodinaBox.Text.Trim(), out int godina) || godina < 1)
            {
                return "Godina članstva mora biti ceo broj veći od 0.";
            }

            if (StatusBox.SelectedItem is not Status_posetioca)
            {
                return "Izaberite status.";
            }

            return null;
        }


        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            string greska = NadjiGresku();
            if (greska != null)
            {
                Greska(greska);
                return;
            }

            int godina = int.Parse(GodinaBox.Text.Trim());
            Adresa adresa = new Adresa(UlicaBox.Text.Trim(), BrojBox.Text.Trim(),
                GradBox.Text.Trim(), DrzavaBox.Text.Trim());

            Rezultat = new Posetilac(ImeBox.Text.Trim(), PrezimeBox.Text.Trim(), DatumPicker.SelectedDate!.Value, adresa,
                TelefonBox.Text.Trim(), EmailBox.Text.Trim(), KartaBox.Text.Trim(), godina,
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
