using System;
using System.Collections.Generic;
using System.Text;

namespace MyFundamenals.Samples
{
    internal class LogicalOperator
    {

        // && AND
        // || OR
        public static void Run()
        {
            Console.WriteLine("What is the temperature?");
            double temp = Convert.ToDouble(Console.ReadLine());

            if (temp >= 10 && temp <= 25)
            {
                Console.WriteLine("Its warm outside");
            }
            else if (temp <= -50 || temp >= 50)
            {
                Console.WriteLine("Its harsh outside");
            }
        }
    }
}
