using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace GUI.Controls
{
    public partial class AlatnaTraka : UserControl
    {
        private bool povezano = false;

        //Pojavljuje se kada kliknes pretragu.
        public event EventHandler<string>? PretragaPokrenuta;

        public string Upit
        {
            get { return PretragaTekst.Text; }
            set { PretragaTekst.Text = value; }
        }

        public AlatnaTraka()
        {
            InitializeComponent();
            Loaded += AlatnaTraka_Loaded;
        }

        private void AlatnaTraka_Loaded(object sender, RoutedEventArgs e)
        {
            Window prozor = Window.GetWindow(this);
            if (prozor == null || povezano)
            {
                return;
            }

           
            prozor.CommandBindings.Add(new CommandBinding(MeniKomande.Pretrazi, Pretrazi_Executed));
            povezano = true;
            CommandManager.InvalidateRequerySuggested();
        }

        private void Pretrazi_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(PretragaTekst.Text) && !PretragaTekst.IsKeyboardFocusWithin)
            {
                PretragaTekst.Focus();
                return;
            }

            PretragaPokrenuta?.Invoke(this, PretragaTekst.Text.Trim());
        }

        private void PretragaTekst_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                MeniKomande.Pretrazi.Execute(null, PretragaTekst);
                e.Handled = true;
            }
        }
    }
}
