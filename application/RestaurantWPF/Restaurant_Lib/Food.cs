using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_Lib
{
    public class Food
    {
        public string Nev { get; init; }

        public string Tipus { get; init; }

        public int Ar { get; init; }

        public Food(string adatSor)
        {
            string[] adatResz = adatSor.Split(';');
            Nev = adatResz[0];
            Tipus = adatResz[1];
            Ar = int.Parse(adatResz[2]);
        }
    }
}
