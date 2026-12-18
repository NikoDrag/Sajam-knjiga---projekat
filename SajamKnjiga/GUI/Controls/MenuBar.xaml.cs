using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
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

            prozor.CommandBindings.Add(new CommandBinding(MeniKomande.Sacuvaj, Sacuvaj_Executed));
            prozor.CommandBindings.Add(new CommandBinding(MeniKomande.OAplikaciji, OAplikaciji_Executed));
            povezano = true;
            CommandManager.InvalidateRequerySuggested();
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

        private void OAplikaciji_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            AboutProzor about = new AboutProzor();
            about.Owner = Window.GetWindow(this);
            about.ShowDialog();
        }
    }
}
