using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace StrandC_CLI
{
    public class Furdo
    {
        public string Nev { get; private set; }
        public string Cim {  get; private set; }
        public int Ar {  get; private set; }
        public int Vizhofok { get; private set; }

        public Furdo(string nev, string cim, int ar, int vizhofok)
        {
            Nev = nev;
            Cim = cim;
            Ar = ar;
            Vizhofok = vizhofok;
        }
        public Furdo (string sor)
        {
            string[] adatok = sor.Split(';');
            Nev = adatok[0];
            Cim = adatok[1];
            Ar = int.Parse(adatok[2]);
            Vizhofok = int.Parse(adatok[3]);
        }

        public int IRSZ()
        {
            return int.Parse(Cim.Substring(0, 4));
        }

        public string Telepules()
        {
            int vesszoHelye = Cim.IndexOf(',');
            return Cim.Substring(5, vesszoHelye - 5);
        }

        public override string ToString()
        {
            return $"{Nev} {Cim} {Ar} {Vizhofok}";
        }
    }
}
