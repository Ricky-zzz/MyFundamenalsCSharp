using System;
using System.Collections.Generic;
using System.Text;

namespace MyFundamenals.Samples
{
    internal class ForLoop
    {
        public static void Run()
        {
            for (int i = 0; i !=10; i++)
            {
                Console.WriteLine("Number " + i);
            }

            Console.WriteLine("Hooray");

            Console.ReadLine();
        }
    }
}
