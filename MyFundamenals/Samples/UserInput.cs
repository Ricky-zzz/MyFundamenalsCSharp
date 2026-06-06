using System;
using System.Collections.Generic;
using System.Text;

namespace MyFundamenals.Samples
{
    internal class UserInput
    {
        public static void Run()
        {
            Console.WriteLine("What is your name?");
            String name = Console.ReadLine() ?? "Unknown" ;

            Console.WriteLine("What is your age?");
            // int age = int.Parse(Console.ReadLine() ?? "0"); one liner but for clarity do explicitly
            String agestring = Console.ReadLine() ?? "0";
            int age = Convert.ToInt32(agestring);

            Console.WriteLine($"Your name is {name} and you are {age} years old.");

            Console.ReadKey();

        }

    }
}
