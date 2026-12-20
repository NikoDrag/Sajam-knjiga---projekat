using System;
using System.Collections.Generic;
using System.Windows;
using Core.Models;
using System.Windows.Controls;

namespace GUI.Prozori
{
    public partial class KnjigaDijalog : Window
    {
        private readonly Knjiga postojeca;

        public Knjiga Rezultat { get; private set; }

        public KnjigaDijalog(Knjiga postojeca = null)
        {
            InitializeComponent();
            this.postojeca = postojeca;
            PoveziProveru();
            IzdavacBox.ItemsSource = App.Servis.IzdavacDAO.Prikaz_izdavaca();

            if (postojeca == null)
            {
                Title = "Nova knjiga";
                OsveziDugme();
                return;
            }

            Title = "Izmena knjige";
            IsbnBox.Text = postojeca.ISBN;
            IsbnBox.IsEnabled = false;
            NazivBox.Text = postojeca.Naziv;
            ZanrBox.Text = postojeca.Zanra;
            GodinaBox.Text = postojeca.Godina_izdanja;
            CenaBox.Text = postojeca.Cena.ToString();
            StraneBox.Text = postojeca.Broj_strana.ToString();
            IzdavacBox.SelectedItem = postojeca.Izdavac;
            OsveziDugme();
        }


        private void PoveziProveru()
        {
            TextBox[] polja = { IsbnBox, NazivBox, ZanrBox, GodinaBox, CenaBox, StraneBox };
            foreach (TextBox polje in polja)
            {
                polje.TextChanged += (s, e) => OsveziDugme();
            }
            IzdavacBox.SelectionChanged += (s, e) => OsveziDugme();
        }

        private void OsveziDugme()
        {
            string greska = NadjiGresku();
            PotvrdiDugme.IsEnabled = greska == null;
            PotvrdiDugme.ToolTip = greska;
        }

        private string NadjiGresku()
        {
            string isbn = IsbnBox.Text.Trim();
            if (isbn == "")
            {
                return "Unesite ISBN.";
            }

            if (postojeca == null && App.Servis.KnjigaDAO.Pronadji_knjigu(isbn) != null)
            {
                return "Knjiga sa tim ISBN-om već postoji.";
            }

            if (NazivBox.Text.Trim() == "")
            {
                return "Unesite naziv.";
            }

            if (ZanrBox.Text.Trim() == "")
            {
                return "Unesite žanr.";
            }

            if (!int.TryParse(GodinaBox.Text.Trim(), out int g) || g < 0 || g > DateTime.Today.Year)
            {
                return "Godina izdanja mora biti broj, najviše " + DateTime.Today.Year + ".";
            }

            if (!int.TryParse(CenaBox.Text.Trim(), out int cena) || cena < 0)
            {
                return "Cena mora biti ceo broj, 0 ili veći.";
            }

            if (!int.TryParse(StraneBox.Text.Trim(), out int strane) || strane < 1)
            {
                return "Broj strana mora biti ceo broj veći od 0.";
            }

            if (IzdavacBox.SelectedItem is not Izdavac)
            {
                return "Izaberite izdavača.";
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

            Rezultat = new Knjiga(IsbnBox.Text.Trim(), NazivBox.Text.Trim(), ZanrBox.Text.Trim(),
                GodinaBox.Text.Trim(), int.Parse(CenaBox.Text.Trim()), int.Parse(StraneBox.Text.Trim()),
                postojeca?.Autori ?? new List<Autor>(),
                IzdavacBox.SelectedItem as Izdavac,
                postojeca?.Posetilci_kupili ?? new List<Posetilac>(),
                postojeca?.Posetilci_lista_zelja ?? new List<Posetilac>());

            DialogResult = true;
        }

        private void Greska(string poruka)
        {
            MessageBox.Show(poruka, Title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
