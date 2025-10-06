using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dolgozat.CS.Ádám
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Egy kg alma ára: 12");
            Console.Write("Hány kilót veszel: ");
            int a = int.Parse(Console.ReadLine());

            int szamolas = a * 12;
            Console.WriteLine($"Ennyi alma ára {szamolas} korona.");

            Console.ReadKey();
        }
    }
}
