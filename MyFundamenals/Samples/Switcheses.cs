using System;
using System.Collections.Generic;
using System.Text;

namespace MyFundamenals.Samples
{
    internal class Switcheses
    {
        public static void Run()
        {
            Console.WriteLine("What sem is now?");
            string? sem = Console.ReadLine();

            switch(sem)
            {
                case "1st":
                    Console.WriteLine("Its the first semester");
                    break;
                case "2nd":
                    Console.WriteLine("Its the second semester");
                    break;
                case "3rd":
                    Console.WriteLine("Its the third semester");
                    break;
                case "4th":
                    Console.WriteLine("Its the fourth semester");
                    break;
                default:
                    Console.WriteLine($"{sem} does not exist");
                    break;
            }
        }
    }
}
