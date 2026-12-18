using System;
using Core.Utils;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
    public class Autor
    {
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public DateTime Datum_rodjenja { get; set; }
        public Adresa Adresa { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Broj_licne_karte { get; set; }
        public int Godine_iskustva { get; set; }
        public List<Knjiga> Knjige { get; set; }

        public Autor()
        {
            Knjige = new List<Knjiga>();
        }

        public Autor(string ime, string prezime, DateTime datum_rodjenja, Adresa adresa, string telefon, string email, string broj_licne_karte, int godine_iskustva, List<Knjiga> knjige)
        {
            Ime = ime;
            Prezime = prezime;
            Datum_rodjenja = datum_rodjenja;
            Adresa = adresa;
            Telefon = telefon;
            Email = email;
            Broj_licne_karte = broj_licne_karte;
            Godine_iskustva = godine_iskustva;
            Knjige = knjige ?? new List<Knjiga>();
        }

        public override string ToString()
        {
            return Ime + ", " + Prezime + ", " + DatumHelper.UString(Datum_rodjenja) + ", " + Adresa + ", " +
                   Telefon + ", " + Email + ", " + Broj_licne_karte + ", " + Godine_iskustva;
        }
    }
}