using System;
using System.Collections.Generic;
using System.Text;

namespace MyFundamenals.Samples
{
    internal class whileLoops
    {
        public static void Run()
        { 
            String? name = "";

            while (name == "")
            {
                Console.WriteLine("enter your name");
                name = Console.ReadLine();
            }

            Console.WriteLine("Hello " + name);

            Console.ReadLine();
        }
    }
}
