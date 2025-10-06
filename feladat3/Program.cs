using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace feladat3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kör kerület, Terület számítása:");
            Console.Write("Add meg a kör Átmérőjét:");
            double r = double.Parse(Console.ReadLine());

            double Kerulet = Math.PI * 2 * r;
            double Terulet = Math.PI * r * r;

            Console.WriteLine($"A kör kerülete:{Math.Round( Kerulet),2}");
            Console.WriteLine($"A kör Területe:{Math.Round(Terulet),2}");

            Console.ReadKey();




        }
    }
}
