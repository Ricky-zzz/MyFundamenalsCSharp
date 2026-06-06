using System;
using System.Collections.Generic;
using System.Text;

namespace MyFundamenals.Samples
{
    internal class Sample4
    {
        // type casting is the process of converting a value from one type to another.

        public static void Run()
        {
            int x = 123;
            double y = x; // implicit casting (int to double)
            double a = 3.14;
            int b = (int)a; // explicit casting (double to int)

            int c = 123;
            double d = c;

            int e = 333;
            string s = e.ToString();
            string ss = $"{e}";

            string g = "@";
            char h = Convert.ToChar(g);
            char i = g[0]; // this returns the char dpending on the index chosen

            string q = "true";
            bool f = Convert.ToBoolean(q);

            Console.WriteLine($"x: {x}, y: {y}");
            Console.WriteLine($"a: {a}, b: {b}");
            Console.WriteLine($"{d}");
            Console.WriteLine(d.GetType());
            Console.WriteLine(s.GetType());
            Console.WriteLine(ss.GetType());
            Console.ReadKey();
        }
    }
}
