using System;

namespace MyFundamenals.Samples
{
    internal class AbstractPractice
    {
        public static void Run()
        {
            // ❌ This will fail because you can't instantiate a generic abstract "Animal"
            // Animal genericAnimal = new Animal(); 

            // ✅ This works perfectly because these are concrete child classes!
            Dog myDog = new Dog();
            Hawk myHawk = new Hawk();

            myDog.MakeSound();  // Prints: The dog barks: Woof Woof!
            myHawk.MakeSound(); // Prints: The hawk screeches: Kaaawww!

            Console.ReadKey();
        }
    }

    // 1. Abstract parent class acts as our conceptual blueprint
    abstract class Animal
    {
        public string kingdom = "Animalia";

        // 2. Abstract method forces every single child animal to define its own sound
        // ps if you want to define a default method but allow overwriting use virtual
        public abstract void MakeSound();
    }

    // 3. Unique child class 1
    class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("The dog barks: Woof Woof!");
        }
    }

    // 4. Unique child class 2
    class Hawk : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("The hawk screeches: Kaaawww!");
        }
    }
}