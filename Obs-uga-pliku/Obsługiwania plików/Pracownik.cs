using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obsługiwania_plików
{
    public class Pracownik
    {
        public string Imie { get; set; }
        public string Nazwisko { get; set; }
        public bool Czydoswiadczony { get; set; }
        public int Ocena { get; set; }
        public Pracownik(string imie, string nazwisko, bool czydoswiadczony, int ocena)
        {
            Imie = imie;
            Nazwisko = nazwisko;
            Czydoswiadczony = czydoswiadczony;
            Ocena = ocena;
        }
    }
}
