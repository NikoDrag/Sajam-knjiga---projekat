using System;
using System.Collections.Generic;
using System.Windows;
using Core.Models;
using System.Windows.Controls;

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
            PoveziProveru();

            if (postojeci == null)
            {
                Title = "Novi autor";
                OsveziDugme();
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
            OsveziDugme();
        }

        private void PoveziProveru()
        {
            TextBox[] polja = { LicnaKartaBox, ImeBox, PrezimeBox, UlicaBox, BrojBox,
                        GradBox, DrzavaBox, TelefonBox, EmailBox, IskustvoBox };

            foreach (TextBox polje in polja)
            {
                polje.TextChanged += (s, e) => OsveziDugme();
            }

            DatumPicker.SelectedDateChanged += (s, e) => OsveziDugme();
        }

        private void OsveziDugme()
        {
            string? greska = NadjiGresku();
            PotvrdiDugme.IsEnabled = greska == null;
            PotvrdiDugme.ToolTip = greska;
        }

        

        private string? NadjiGresku()
        {
            string licnaKarta = LicnaKartaBox.Text.Trim();
            if (licnaKarta == "")
            {
                return "Unesite broj lične karte.";
            }

            if (postojeci == null && App.Servis.AutorDAO.Pronadji_autora(licnaKarta) != null)
            {
                return "Autor sa tim brojem lične karte već postoji.";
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
                
            if (!int.TryParse(IskustvoBox.Text.Trim(), out int iskustvo) || iskustvo < 0)
            {
                return "Godine iskustva moraju biti ceo broj, 0 ili veći.";
            }
                
            return null;
        }


        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            string? greska = NadjiGresku();
            if (greska != null)
            {
                Greska(greska);
                return;
            }

            int iskustvo = int.Parse(IskustvoBox.Text.Trim());
            Adresa adresa = new Adresa(UlicaBox.Text.Trim(), BrojBox.Text.Trim(),
                GradBox.Text.Trim(), DrzavaBox.Text.Trim());

            Rezultat = new Autor(ImeBox.Text.Trim(), PrezimeBox.Text.Trim(), DatumPicker.SelectedDate!.Value, adresa,
                TelefonBox.Text.Trim(), EmailBox.Text.Trim(), LicnaKartaBox.Text.Trim(), iskustvo,
                postojeci?.Knjige ?? new List<Knjiga>());

            DialogResult = true;
        }

        private void Greska(string poruka)
        {
            MessageBox.Show(poruka, Title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
