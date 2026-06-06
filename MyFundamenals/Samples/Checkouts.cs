using System;
using System.Collections.Generic;
using System.Text;

namespace MyFundamenals.Samples
{
    internal class Checkouts
    {
        public static void Run()
        {
            List<double> shoppingCart = new List<double>();
            string? input = "";

            Console.WriteLine("Welcome to the Dynamic Register!");
            Console.WriteLine("Enter item prices. Type 'done' when finished.");
            Console.WriteLine("--------------------------------------------");

            while (true)
            {
                Console.Write("Enter price: ");
                input = Console.ReadLine();

                if (input != null && input.ToLower().Trim() == "done")
                {
                    break; 
                }

                if (double.TryParse(input, out double price))
                {
                    shoppingCart.Add(price);
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid price. Try again, or type 'done'.");
                    Console.ResetColor();
                }
            }

            double total = Checkout(shoppingCart.ToArray());

            Console.WriteLine("--------------------------------------------");
            Console.WriteLine($"Total Items Bought: {shoppingCart.Count}");
            Console.WriteLine($"Grand Total: ${total:F2}"); // :F2 formats it nicely as currency ($0.00)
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
