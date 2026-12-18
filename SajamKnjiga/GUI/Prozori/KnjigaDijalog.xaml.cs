using System;
using System.Collections.Generic;
using System.Windows;
using Core.Models;

namespace GUI.Prozori
{
    public partial class KnjigaDijalog : Window
    {
        private readonly Knjiga? postojeca;

        public Knjiga? Rezultat { get; private set; }

        public KnjigaDijalog(Knjiga? postojeca = null)
        {
            InitializeComponent();
            this.postojeca = postojeca;
            IzdavacBox.ItemsSource = App.Servis.IzdavacDAO.Prikaz_izdavaca();

            if (postojeca == null)
            {
                Title = "Nova knjiga";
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
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            string isbn = IsbnBox.Text.Trim();
            string naziv = NazivBox.Text.Trim();

            if (isbn == "" || naziv == "")
            {
                Greska("ISBN i naziv su obavezni.");
                return;
            }
            if (postojeca == null && App.Servis.KnjigaDAO.Pronadji_knjigu(isbn) != null)
            {
                Greska("Knjiga sa tim ISBN-om već postoji.");
                return;
            }
            string godina = GodinaBox.Text.Trim();
            if (!int.TryParse(godina, out int g) || g < 0 || g > DateTime.Today.Year)
            {
                Greska("Godina izdanja mora biti broj, najviše " + DateTime.Today.Year + ".");
                return;
            }
            if (!int.TryParse(CenaBox.Text.Trim(), out int cena) || cena < 0)
            {
                Greska("Cena mora biti ceo broj, 0 ili veći.");
                return;
            }
            if (!int.TryParse(StraneBox.Text.Trim(), out int strane) || strane < 1)
            {
                Greska("Broj strana mora biti ceo broj veći od 0.");
                return;
            }

            Rezultat = new Knjiga(isbn, naziv, ZanrBox.Text.Trim(), godina, cena, strane,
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
