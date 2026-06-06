using System;
using System.Collections.Generic;
using System.Text;

namespace MyFundamenals.Samples
{
    internal class Inheritance
    {
        public static void Run()
        {
            // inheritance = 1 or more child classes recieving fields, methods, etc. from a common parent

            Cars car = new Cars();
            Bicycle bicycle = new Bicycle();
            bicycle.speed = 1;
            Boat boat = new Boat();

            Console.WriteLine(car.speed);
            Console.WriteLine(car.wheels);
            car.go();

            Console.WriteLine(bicycle.speed);
            Console.WriteLine(bicycle.wheels);
            bicycle.go();

            Console.WriteLine(boat.speed);
            Console.WriteLine(boat.wheels);
            boat.go();

            Console.ReadKey();
        }
    }
    class Vehicle
    {
        public int speed = 0;

        public void go()
        {
            Console.WriteLine("This vehicle is moving!");
        }
    }
    class Cars : Vehicle
    {
        public int wheels = 4;
    }
    class Bicycle : Vehicle
    {
        public int wheels = 2;
    }
    class Boat : Vehicle
    {
        public int wheels = 0;
    }
}

