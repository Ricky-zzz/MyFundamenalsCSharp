using System;
using System.Collections.Generic;
using System.Text;

namespace MyFundamenals.Samples
{
    internal class Arithmetic
    {
        public static void Run()
        {
            int a = 13;
            int b = 5;

            // double z = (float)a / b;
            double z = (float)a % b;
            //a++;
            //b--;
            Console.WriteLine($"{z}");
            Console.WriteLine($"{z:F2}");
            // Console.WriteLine($"{b}");
            // Console.WriteLine($"Addition: {a} + {b} = {a + b}");
            // Console.WriteLine($"Subtraction: {a} - {b} = {a - b}");
            // Console.WriteLine($"Multiplication: {a} * {b} = {a * b}");
            // Console.WriteLine($"Division: {a} / {b} = {a / b}");
            // Console.WriteLine($"Modulus: {a} % {b} = {a % b}");
            Console.ReadKey();
        }
    }
}
