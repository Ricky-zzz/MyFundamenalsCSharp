using System;
using System.Collections.Generic;

namespace MyFundamenals.Samples
{
    internal class InterfaceSample
    {
        public static void Run()
        {
            List<ISellable> shoppingCart = new List<ISellable>();

            shoppingCart.Add(new Clothing { Size = "L", Price = 50.00 });       // Sellable & Discountable
            shoppingCart.Add(new Furniture { Dimensions = "1x1", Price = 200.00 }); // Sellable & Discountable
            shoppingCart.Add(new Laptop { Brand = "PremiumBook", Price = 1200.00 }); // Sellable ONLY

            double totalBill = 0;

            foreach (ISellable item in shoppingCart)
            {
                // 1. SMART CHECK: Does this specific item implement IDiscountable?
                if (item is IDiscountable discountableItem)
                {
                    // If YES, C# temporarily treats it as an IDiscountable object and applies the math
                    discountableItem.ApplyDiscount(10);
                }
                else
                {
                    // If NO, it skips the discount entirely!
                    Console.WriteLine($"{item.GetType().Name} is premium. No discount allowed.");
                }

                // 2. Everyone has a price, so we add whatever the current price is to the bill
                totalBill += item.Price;
            }

            Console.WriteLine($"Total Checkout Bill: ${totalBill}");
            Console.ReadKey();
        }

        // =======================================================
        // INTERFACES
        // =======================================================

        public interface ISellable
        {
            double Price { get; set; }
        }

        public interface IDiscountable
        {
            void ApplyDiscount(double percentage);
        }

        // =======================================================
        // IMPLEMENTING CLASSES
        // =======================================================

        // Clothing chooses to sign BOTH contracts
        class Clothing : ISellable, IDiscountable
        {
            public string Size { get; set; } = "M";
            public double Price { get; set; } = 29.99;

            public void ApplyDiscount(double percentage)
            {
                Price -= Price * (percentage / 100);
                Console.WriteLine($"Clothing discounted! New Price: ${Price}");
            }
        }

        // Furniture chooses to sign BOTH contracts
        class Furniture : ISellable, IDiscountable
        {
            public string Dimensions { get; set; } = "2m x 1m";
            public double Price { get; set; } = 249.99;

            public void ApplyDiscount(double percentage)
            {
                Price -= Price * (percentage / 100);
                Console.WriteLine($"Furniture discounted! New Price: ${Price}");
            }
        }

        // Laptop only signs ISellable. It completely ignores discounts!
        class Laptop : ISellable
        {
            public string Brand { get; set; } = "Generic";
            public double Price { get; set; } = 999.99;
            // Notice: No ApplyDiscount method is required here at all. The compiler is happy!
        }
    }
}