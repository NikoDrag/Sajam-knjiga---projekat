using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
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

            prozor.CommandBindings.Add(new CommandBinding(MeniKomande.OAplikaciji, OAplikaciji_Executed));
            povezano = true;
            CommandManager.InvalidateRequerySuggested();
        }

        private void OAplikaciji_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            AboutProzor about = new AboutProzor();
            about.Owner = Window.GetWindow(this);
            about.ShowDialog();
        }
    }
}
