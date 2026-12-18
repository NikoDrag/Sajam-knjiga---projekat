using System.Windows.Input;

namespace GUI.Controls
{
    public static class MeniKomande
    {
        public static readonly RoutedUICommand Novi = Napravi("New", "Novi", new KeyGesture(Key.N, ModifierKeys.Control));
        public static readonly RoutedUICommand Sacuvaj = Napravi("Save", "Sacuvaj", new KeyGesture(Key.S, ModifierKeys.Control));

        public static readonly RoutedUICommand OtvoriPosetioce = Napravi("Posetioci", "OtvoriPosetioce", new KeyGesture(Key.D1, ModifierKeys.Control));
        public static readonly RoutedUICommand OtvoriKnjige = Napravi("Knjige", "OtvoriKnjige", new KeyGesture(Key.D2, ModifierKeys.Control));
        public static readonly RoutedUICommand OtvoriAutore = Napravi("Autori", "OtvoriAutore", new KeyGesture(Key.D3, ModifierKeys.Control));
        public static readonly RoutedUICommand OtvoriIzdavace = Napravi("Izdavači", "OtvoriIzdavace", new KeyGesture(Key.D4, ModifierKeys.Control));

        public static readonly RoutedUICommand Zatvori = Napravi("Close", "Zatvori", null);

        public static readonly RoutedUICommand Izmeni = Napravi("Edit", "Izmeni", new KeyGesture(Key.E, ModifierKeys.Control));
        public static readonly RoutedUICommand Obrisi = Napravi("Delete", "Obrisi", new KeyGesture(Key.Delete));

        public static readonly RoutedUICommand Pretrazi = Napravi("Search", "Pretrazi", new KeyGesture(Key.F, ModifierKeys.Control));
        public static readonly RoutedUICommand OAplikaciji = Napravi("About", "O Aplikaciji", new KeyGesture(Key.F1));

        private static RoutedUICommand Napravi(string tekst, string ime, KeyGesture? precica)
        {
            InputGestureCollection precice = new InputGestureCollection();
            if (precica != null)
            {
                precice.Add(precica);
            }
            return new RoutedUICommand(tekst, ime, typeof(MeniKomande), precice);
        }
    }
}
