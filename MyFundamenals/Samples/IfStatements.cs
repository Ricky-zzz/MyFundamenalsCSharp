using System;
using System.Collections.Generic;
using System.Text;

namespace MyFundamenals.Samples
{
    internal class IfStatements
    {
        public static void Run()
        {
            Console.WriteLine("What is your Age?");
            int age = Convert.ToInt32(Console.ReadLine());

            if (age >= 100) 
            {
                Console.WriteLine("Your too old");
            }
            else if (age >= 18)
            {
                Console.WriteLine("Your too elligeble");
            }
            else if (age < 0)
            {
                Console.WriteLine("Your not yet born");
            }
            else
            {
                Console.WriteLine("Your not elligible");
            }
        }

        public static void Run2()
        {
            Console.WriteLine("What is your name?");
            string? name = Console.ReadLine();

            if (name == "") 
            {
                Console.WriteLine("you did not type a name");
            }
            else
            {
                Console.WriteLine($"Your name is {name}");
            }
        }
    }
}
