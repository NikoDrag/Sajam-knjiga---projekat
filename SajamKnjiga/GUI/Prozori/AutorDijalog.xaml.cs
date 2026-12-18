using System;
using System.Collections.Generic;
using System.Windows;
using Core.Models;

namespace GUI.Prozori
{
    public partial class AutorDijalog : Window
    {
        private readonly Autor? postojeci;

        public Autor? Rezultat { get; private set; }

        public AutorDijalog(Autor? postojeci = null)
        {
            InitializeComponent();
            this.postojeci = postojeci;

            if (postojeci == null)
            {
                Title = "Novi autor";
                return;
            }

            Title = "Izmena autora";
            LicnaKartaBox.Text = postojeci.Broj_licne_karte;
            LicnaKartaBox.IsEnabled = false;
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
            TelefonBox.Text = postojeci.Telefon;
            EmailBox.Text = postojeci.Email;
            IskustvoBox.Text = postojeci.Godine_iskustva.ToString();
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            string licnaKarta = LicnaKartaBox.Text.Trim();
            string ime = ImeBox.Text.Trim();
            string prezime = PrezimeBox.Text.Trim();

            if (licnaKarta == "" || ime == "" || prezime == "")
            {
                Greska("Broj lične karte, ime i prezime su obavezni.");
                return;
            }
            if (postojeci == null && App.Servis.AutorDAO.Pronadji_autora(licnaKarta) != null)
            {
                Greska("Autor sa tim brojem lične karte već postoji.");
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
            if (!int.TryParse(IskustvoBox.Text.Trim(), out int iskustvo) || iskustvo < 0)
            {
                Greska("Godine iskustva moraju biti ceo broj, 0 ili veći.");
                return;
            }

            Adresa adresa = new Adresa(UlicaBox.Text.Trim(), BrojBox.Text.Trim(),
                GradBox.Text.Trim(), DrzavaBox.Text.Trim());

            Rezultat = new Autor(ime, prezime, DatumPicker.SelectedDate.Value, adresa,
                TelefonBox.Text.Trim(), email, licnaKarta, iskustvo,
                postojeci?.Knjige ?? new List<Knjiga>());

            DialogResult = true;
        }

        private void Greska(string poruka)
        {
            MessageBox.Show(poruka, Title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
