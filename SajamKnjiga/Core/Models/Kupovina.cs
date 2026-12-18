using System;
using Core.Utils;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
    
    public class Kupovina
    {
        public Posetilac Posetilac
            { get; set; }
        public Knjiga Knjiga
        { get; set; }
        public DateTime Datum_kupovine
        { get; set; }
        public float Ocena
        { get; set; }
        public string Komentar
        { get; set; }

        public Kupovina()
        {
       
        }
        public Kupovina(Posetilac posetilac, Knjiga knjiga, DateTime datum_kupovine,
            float ocena,string komentar)
        {
            Posetilac = posetilac;
            Knjiga = knjiga;
            Datum_kupovine = datum_kupovine;
            Ocena = ocena;
            Komentar = komentar;
        }

        public override string ToString()
        {
            return Posetilac + ", " + Knjiga + ", " + DatumHelper.UString(Datum_kupovine) + ", " +
                   Ocena + ", " + Komentar;
        }
    }
}
