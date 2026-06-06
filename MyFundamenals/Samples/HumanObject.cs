using System;
using System.Collections.Generic;
using System.Text;

namespace MyFundamenals.Samples
{

    internal class HumanObject
    {
        public String name = "unkown";
        public int age = 0;

        public static void Run()
        {   
             HumanObject human1 = new HumanObject();
             HumanObject human2 = new HumanObject();
             
             human1.name  = "Test";
             human2.name  = "Test2";
             human1.age = 30;
             human2.age = 40;
             
             human1.Sleep();
             human2.Sleep();
             human1.Eat();
             human2.Eat();
        }

        public void Eat()
        {
            Console.WriteLine(name + " is eating");
        }
        public void Sleep()
        {
            Console.WriteLine(name + " is sleeping");
        }
    }
}
