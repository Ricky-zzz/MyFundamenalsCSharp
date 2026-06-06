using System;
using System.Collections.Generic;
using System.Text;

namespace MyFundamenals.Samples
{
    internal class Calculator
    {
        public static void Run()
        {
            // 1. Declare the choice variable OUTSIDE the loop so the 'while' condition can see it
            string? continueChoice = "";

            do
            {
                // Clear the screen each time it restarts to keep it looking clean!
                Console.Clear();

                double num1 = 0;
                double num2 = 0;
                double result = 0;
                string op = "";

                Console.WriteLine("---------------");
                Console.WriteLine("CalcES");
                Console.WriteLine("---------------");

                Console.WriteLine("Enter number 1");
                while (!double.TryParse(Console.ReadLine(), out num1))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid input. Please enter a valid number:");
                    Console.ResetColor();
                }

                Console.WriteLine("Enter number 2");
                while (!double.TryParse(Console.ReadLine(), out num2))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid input. Please enter a valid number:");
                    Console.ResetColor();
                }

                Console.WriteLine("Enter Operation");
                Console.WriteLine("+ | Addition");
                Console.WriteLine("- | Subtraction");
                Console.WriteLine("* | Multiplication");
                Console.WriteLine("/ | Division");

                op = Console.ReadLine() ?? "";

                result = calculateResult(num1, num2, op);
                Console.WriteLine($"Result: {result}");
                Console.WriteLine("---------------");

                Console.WriteLine("Do you want to continue? (y/n):");
                continueChoice = Console.ReadLine();

                if (continueChoice != null)
                {
                    continueChoice = continueChoice.ToLower().Trim();
                }

            } while (continueChoice == "y"); 

            Console.WriteLine("Thank you for using CalcES! Press any key to exit.");
            Console.ReadKey();
        }
        private static double calculateResult(double num1, double num2, string op)
        {
            switch (op)
            {
                case "+":
                    return num1 + num2; 
                case "-":
                    return num1 - num2;
                case "*":
                    return num1 * num2;
                case "/":
                    if (num2 != 0) 
                    {
                        return num1 / num2;
                    }
                    else
                    {
                        Console.WriteLine("Error: Cannot divide by zero.");
                        return 0; 
                    }
                default:
                    Console.WriteLine("Invalid Operation selected.");
                    return 0; 
            }
        }
    }
}
