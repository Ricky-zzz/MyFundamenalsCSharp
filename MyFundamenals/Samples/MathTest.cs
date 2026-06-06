using System;
using System.Collections.Generic;
using System.Text;

namespace MyFundamenals.Samples
{
    internal class MathTest
    {
        public static void Run()
        {
            double x = 3.13;
            double y = 2.5;

            // double a = Math.Pow(x,3);
            // double a = Math.Sqrt(x);
            // double a = Math.Abs(x);
            // double a = Math.Round(x);
            double a = Math.Ceiling(x);
            double b = Math.Floor(x);

            double c = Math.Max(x,y);
            double d = Math.Min(x,y);

            Console.WriteLine(a);
            Console.WriteLine(b);
            Console.WriteLine(c);
            Console.WriteLine(d);

            Console.ReadLine();
        }
    }
}
