using System;
using System.Collections.Generic;
using System.Text;

namespace MyFundamenals.Samples
{
    internal class RandomNumbers
    {
        public static void Run()
        {
            // Create a new instance of the Random class
            Random random = new Random();
            // Generate a random integer between 0 and 100
            int randomInt = random.Next(0, 101);
            Console.WriteLine($"Random Integer: {randomInt}");
            // Generate a random double between 0.0 and 1.0
            double randomDouble = random.NextDouble();
            Console.WriteLine($"Random Double: {randomDouble}");
            // Generate a random integer between 1 and 10
            int randomIntRange = random.Next(1, 11);
            Console.WriteLine($"Random Integer (1-10): {randomIntRange}");
            Console.ReadKey();
        }
    }
}
