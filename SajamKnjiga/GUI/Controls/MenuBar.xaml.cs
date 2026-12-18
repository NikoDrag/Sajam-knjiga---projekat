using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Core.Models;
using Core.Services;
using GUI.Prozori;

namespace GUI.Controls
{
    public partial class MenuBar : UserControl
    {
        private bool povezano = false;

        public MenuBar()
        {
            InitializeComponent();
            Loaded += MenuBar_Loaded;
        }

        private void MenuBar_Loaded(object sender, RoutedEventArgs e)
        {
            Window prozor = Window.GetWindow(this);
            if (prozor == null || povezano)
            {
                return;
            }

            prozor.CommandBindings.Add(new CommandBinding(MeniKomande.Novi, Novi_Executed, Novi_CanExecute));
            prozor.CommandBindings.Add(new CommandBinding(MeniKomande.Izmeni, Izmeni_Executed, Izmeni_CanExecute));
            prozor.CommandBindings.Add(new CommandBinding(MeniKomande.Obrisi, Obrisi_Executed, Obrisi_CanExecute));
            prozor.CommandBindings.Add(new CommandBinding(MeniKomande.OtvoriIzdavace, OtvoriIzdavace_Executed));
            prozor.CommandBindings.Add(new CommandBinding(MeniKomande.Sacuvaj, Sacuvaj_Executed));
            prozor.CommandBindings.Add(new CommandBinding(MeniKomande.OAplikaciji, OAplikaciji_Executed));
            povezano = true;
            CommandManager.InvalidateRequerySuggested();
        }

        private string IzabraniTab()
        {
            TabControl? tabovi = Window.GetWindow(this)?.FindName("GlavniTabControl") as TabControl;
            TabItem? tab = tabovi?.SelectedItem as TabItem;
            return tab?.Header as string ?? "";
        }

        private DataGrid? Tabela(string ime)
        {
            return Window.GetWindow(this)?.FindName(ime) as DataGrid;
        }

        private void OsveziTabelu(string ime)
        {
            DataGrid? tabela = Tabela(ime);
            if (tabela != null && tabela.ItemsSource != null)
            {
                tabela.Items.Refresh();
            }
        }

        private void Novi_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            string tab = IzabraniTab();
            e.CanExecute = tab == "Posetioci" || tab == "Autori" || tab == "Knjige";
        }

        private void Novi_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            string tab = IzabraniTab();
            if (tab == "Posetioci")
            {
                PosetilacDijalog dijalog = new PosetilacDijalog();
                dijalog.Owner = Window.GetWindow(this);
                if (dijalog.ShowDialog() == true && dijalog.Rezultat != null)
                {
                    App.Servis.PosetilacDAO.Dodavanje_posetioca(dijalog.Rezultat);
                    OsveziTabelu("PosetiociGrid");
                }
            }
            else if (tab == "Autori")
            {
                AutorDijalog dijalog = new AutorDijalog();
                dijalog.Owner = Window.GetWindow(this);
                if (dijalog.ShowDialog() == true && dijalog.Rezultat != null)
                {
                    App.Servis.AutorDAO.Dodavanje_autora(dijalog.Rezultat);
                    OsveziTabelu("AutoriGrid");
                }
            }
            else if (tab == "Knjige")
            {
                KnjigaDijalog dijalog = new KnjigaDijalog();
                dijalog.Owner = Window.GetWindow(this);
                if (dijalog.ShowDialog() == true && dijalog.Rezultat != null)
                {
                    App.Servis.KnjigaDAO.Dodavanje_knjige(dijalog.Rezultat);
                    OsveziTabelu("KnjigeGrid");
                }
            }
        }

        private void Izmeni_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            string tab = IzabraniTab();
            e.CanExecute = tab == "Posetioci" || tab == "Autori" || tab == "Knjige";
        }

        private void Izmeni_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (IzabraniTab() == "Posetioci")
            {
                if (Tabela("PosetiociGrid")?.SelectedItem is not Posetilac izabrani)
                {
                    MessageBox.Show("Izaberite posetioca u tabeli.", "Edit", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                PosetilacDijalog dijalog = new PosetilacDijalog(izabrani);
                dijalog.Owner = Window.GetWindow(this);
                if (dijalog.ShowDialog() == true && dijalog.Rezultat != null)
                {
                    App.Servis.PosetilacDAO.Izmena_posetioca(dijalog.Rezultat);
                    OsveziTabelu("PosetiociGrid");
                }
            }
            else if (IzabraniTab() == "Autori")
            {
                if (Tabela("AutoriGrid")?.SelectedItem is not Autor izabrani)
                {
                    MessageBox.Show("Izaberite autora u tabeli.", "Edit", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                AutorDijalog dijalog = new AutorDijalog(izabrani);
                dijalog.Owner = Window.GetWindow(this);
                if (dijalog.ShowDialog() == true && dijalog.Rezultat != null)
                {
                    App.Servis.AutorDAO.Izmena_autora(dijalog.Rezultat);
                    OsveziTabelu("AutoriGrid");
                }
            }
            else if (IzabraniTab() == "Knjige")
            {
                if (Tabela("KnjigeGrid")?.SelectedItem is not Knjiga izabrana)
                {
                    MessageBox.Show("Izaberite knjigu u tabeli.", "Edit", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                KnjigaDijalog dijalog = new KnjigaDijalog(izabrana);
                dijalog.Owner = Window.GetWindow(this);
                if (dijalog.ShowDialog() == true && dijalog.Rezultat != null)
                {
                    App.Servis.KnjigaDAO.Izmena_knjige(dijalog.Rezultat);
                    OsveziTabelu("KnjigeGrid");
                }
            }
        }

        private void Obrisi_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            string tab = IzabraniTab();
            e.CanExecute = tab == "Posetioci" || tab == "Autori" || tab == "Knjige";
        }

        private bool PotvrdiBrisanje(string sta)
        {
            MessageBoxResult odgovor = MessageBox.Show("Da li ste sigurni da želite da obrišete " + sta + "?",
                "Delete", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);
            return odgovor == MessageBoxResult.Yes;
        }

        private void Obrisi_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            string tab = IzabraniTab();
            if (tab == "Posetioci")
            {
                if (Tabela("PosetiociGrid")?.SelectedItem is not Posetilac p)
                {
                    MessageBox.Show("Izaberite posetioca u tabeli.", "Delete", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                if (PotvrdiBrisanje("posetioca " + p.Ime + " " + p.Prezime))
                {
                    App.Servis.Obrisi_posetioca(p.Broj_clanske_karte);
                    OsveziTabelu("PosetiociGrid");
                }
            }
            else if (tab == "Autori")
            {
                if (Tabela("AutoriGrid")?.SelectedItem is not Autor a)
                {
                    MessageBox.Show("Izaberite autora u tabeli.", "Delete", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                if (PotvrdiBrisanje("autora " + a.Ime + " " + a.Prezime))
                {
                    App.Servis.Obrisi_autora(a.Broj_licne_karte);
                    OsveziTabelu("AutoriGrid");
                }
            }
            else if (tab == "Knjige")
            {
                if (Tabela("KnjigeGrid")?.SelectedItem is not Knjiga k)
                {
                    MessageBox.Show("Izaberite knjigu u tabeli.", "Delete", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                if (PotvrdiBrisanje("knjigu " + k.Naziv))
                {
                    App.Servis.Obrisi_knjigu(k.ISBN);
                    OsveziTabelu("KnjigeGrid");
                }
            }
        }

        private void Sacuvaj_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            SajamService servis = App.Servis;
            try
            {
                servis.PosetilacDAO.Sacuvaj_u_fajl();
                servis.KnjigaDAO.Sacuvaj_u_fajl();
                servis.AutorDAO.Sacuvaj_u_fajl();
                servis.IzdavacDAO.Sacuvaj_u_fajl();
                servis.KupovinaDAO.Sacuvaj_u_fajl();
                MessageBox.Show("Podaci su sačuvani.", "Save", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri čuvanju: " + ex.Message, "Save", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OtvoriIzdavace_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            IzdavaciProzor izdavaci = new IzdavaciProzor();
            izdavaci.Owner = Window.GetWindow(this);
            izdavaci.ShowDialog();
            OsveziTabelu("KnjigeGrid");
        }

        private void OAplikaciji_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            AboutProzor about = new AboutProzor();
            about.Owner = Window.GetWindow(this);
            about.ShowDialog();
        }
    }
}
