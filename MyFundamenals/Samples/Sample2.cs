using System;
using System.Collections.Generic;
using System.Text;

namespace MyFundamenals.Samples
{
    internal class Sample2
    {
        public static void Run()
        {
            int x;
            x = 123;

            int y = 321;

            int z = x + y;

            int age = 17; // ints are numbers
            double height = 1.75; // double are decimals

            bool alive = false; // bool stores true or false

            char symbol = 'X'; // only one character

            string name = "John Doe"; // string is a sequence of characters

            Console.WriteLine(x);
            Console.WriteLine(y);
            Console.WriteLine(z);
            Console.WriteLine($"Your age is {age}");
            Console.WriteLine($"Your height is {height} inches");
            Console.WriteLine($"Are you alive? {alive}");
            Console.WriteLine($"Your symbol is {symbol}");
            Console.WriteLine($"Your name is {name}");



            Console.ReadKey();
        }

    }
}
