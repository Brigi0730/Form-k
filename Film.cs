using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Filmek
{
    class Filmek
    {
        public string Cim { get; set; }
        public string Rendezo { get; set; }
        public string Mufaj { get; set; }
        public int Ev { get; set; }
        public double Ertekeles { get; set; }

        public Filmek(string sor)
        {
            string[] adatok = sor.Split(';');

            Cim = adatok[0];
            Rendezo = adatok[1];
            Mufaj = adatok[2];
            Ev = Convert.ToInt32(adatok[3]);
            Ertekeles = Convert.ToDouble(adatok[4]);
        }
    }
    internal class Film
    {
    }
}
