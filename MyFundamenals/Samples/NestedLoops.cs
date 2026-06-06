using System;
using System.Collections.Generic;
using System.Text;

namespace MyFundamenals.Samples
{
    internal class NestedLoops
    {
        public static void Run()
        {
            Console.WriteLine("Num of Rows");
            int rows = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Num of Columns");
            int cols = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < rows; i++)
            { 
               for (int j = 0; j < cols; j++)
                {
                    Console.Write("#");
                }
               Console.WriteLine();
            }
            Console.ReadLine();
        }
    }
}
