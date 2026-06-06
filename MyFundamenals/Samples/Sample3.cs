using System;
using System.Collections.Generic;
using System.Text;

namespace MyFundamenals.Samples
{
    internal class Sample3
    {
        // COnstants are immutable values which are known at compile time
        // and do not change for the life of the program.

        const double Pi = 3.14159;

        public static void Run()
        {
            Console.WriteLine($"The value of Pi is {Pi}");
            // Pi = 3.14; // This will cause a compile-time error because Pi is a constant
            Console.ReadKey();
        }
    }
}
