using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Feladat2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Első szám:");
            double a= double.Parse(Console.ReadLine());
            Console.Write("Második szám:");
            double b = double.Parse(Console.ReadLine());

            double eredmeny= a / b;

            double maradek = a % b;

            Console.WriteLine($"{a}:{b}={eredmeny}, maradék {maradek}");

            Console.ReadKey();


        }
    }
}
