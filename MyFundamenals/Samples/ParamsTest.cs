using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;

namespace MyFundamenals.Samples
{
    internal class ParamsTest
    {
        public static void Run()
        {
            double total = Checkout(9,5.15,10,11,6.7);

            Console.WriteLine($"The total checkout price is: ${total}");

            Console.ReadLine();
        }

        private static double Checkout(params double[] prices)
        {
            double total = 0;
            foreach (double price in prices)
            {
                total += price;
            }

            return total;
        }


    }
}
