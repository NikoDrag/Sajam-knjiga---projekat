using System;
using System.Globalization;

namespace Core.Utils
{
    // Jedno mesto za format datuma, da DAO, servisi i konzola citaju i pisu isto.
    public static class DatumHelper
    {
        public const string Format = "dd.MM.yyyy";

        public static bool PokusajParsiranje(string tekst, out DateTime datum)
        {
            return DateTime.TryParseExact(tekst?.Trim(), Format, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out datum);
        }

        // Koristi se pri ucitavanju iz fajla: neispravan datum ne srusi program, vec postaje DateTime.MinValue.
        public static DateTime Parsiraj(string tekst)
        {
            return PokusajParsiranje(tekst, out DateTime datum) ? datum : DateTime.MinValue;
        }

        public static string UString(DateTime datum)
        {
            return datum.ToString(Format, CultureInfo.InvariantCulture);
        }
    }
}
