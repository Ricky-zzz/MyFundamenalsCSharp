using System;
using System.Collections.Generic;
using System.Text;

namespace MyFundamenals.Samples
{
    internal class MultidimensionalArray
    {
        public static void Run()
        {
            // Create a dynamic List where each item in the list is an array of strings (a row)
            List<string[]> dynamicParkingLot = new List<string[]>
    {
        new string[] { "Mustang", "F-150", "Explorer" },   // Row 0
        new string[] { "Corvette", "Camaro", "Silverado" }, // Row 1
        new string[] { "Corolla", "Camry", "Rav4" }         // Row 2
    };

            // Update a specific spot (Row 0, Column 2)
            dynamicParkingLot[0][2] = "Fusion";

            dynamicParkingLot.Add(new string[] { "Tacoma", "Tundra", "Prius" });

            // Printing the dynamic list
            foreach (string[] row in dynamicParkingLot)
            {
                foreach (string car in row)
                {
                    Console.Write(car + " ");
                }
                Console.WriteLine();
            }

            Console.ReadKey();
        }
    }
}
