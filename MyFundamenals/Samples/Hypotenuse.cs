using System;
using System.Collections.Generic;
using System.Text;

namespace MyFundamenals.Samples
{
    internal class Hypotenuse
    {
        public static void Run()
        {
            // hypotenuse is c = sqrt(a^2 + b^2)
            Console.WriteLine("Hypotenuse Calculator");

            Console.WriteLine("What is the value of A");
            double a = 0;
            while (!double.TryParse(Console.ReadLine(), out  a))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("That is not a valid number.");
                Console.ResetColor();
            }

            double b = 0;
            while (true) 
            {
                Console.WriteLine("What is the value of B");
                try
                {
                    b = Convert.ToDouble(Console.ReadLine());
                    break;
                }
                catch (FormatException)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("That is not a valid number.");
                    Console.ResetColor();
                }
            }

            double c = Math.Sqrt((a * a) + (b * b));

            Console.WriteLine($"The hypotenuse of a triangle with sides {a} and {b} is {c}");

            Console.ReadLine();

        }
    }
}
