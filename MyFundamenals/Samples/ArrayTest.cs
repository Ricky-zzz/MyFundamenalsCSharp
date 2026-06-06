using System;
using System.Collections.Generic;
using System.Text;

namespace MyFundamenals.Samples
{
    internal class ArrayTest
    {
        public static void Run()
        {

            String[] cars = { "BMW", "Covette", "Ducatti" };

            foreach (String car in cars)
            {
                Console.WriteLine(car);
            }

            // for (int i = 0; i < cars.Length; i++)
            // {
            //     Console.WriteLine(cars[i]);
            // }

            Console.ReadLine();
        }
    }
}
