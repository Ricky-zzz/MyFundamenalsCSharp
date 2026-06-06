using System;

namespace MyFundamenals.Samples
{
    internal class EnumPractice
    {
        public static void Run()
        {
            // Set console to UTF-8 to support the status emojis properly
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("--- 1. Creating Orders with Enums ---");
            // We create orders and assign them strict, type-safe statuses
            Order order1 = new Order(101, "Mechanical Keyboard", OrderStatus.Pending);
            Order order2 = new Order(102, "Gaming Mouse", OrderStatus.Shipped);

            order1.DisplayOrderSummary();
            order2.DisplayOrderSummary();


            Console.WriteLine("\n--- 2. Processing Orders via Switch Statements ---");
            // Simulating a warehouse worker updating the fulfillment status
            ProcessOrder(order1);


            Console.WriteLine("\n--- 3. Advanced: Parsing String Data to Enum ---");
            // Real-World Scenario: You receive raw string text from an API response or a database.
            // How do you convert that text back into a strict C# Enum?
            string rawDataFromDatabase = "Delivered";

            // Enum.TryParse safely checks if the string matches any of our enum options
            if (Enum.TryParse(rawDataFromDatabase, out OrderStatus parsedStatus))
            {
                Console.WriteLine($"✅ Successfully converted string \"{rawDataFromDatabase}\" into Enum!");
                Order order3 = new Order(103, "USB-C Cable", parsedStatus);
                order3.DisplayOrderSummary();
            }
            else
            {
                Console.WriteLine("❌ Failed to parse: The string does not match any valid OrderStatus.");
            }

            Console.ReadKey();
        }

        // A business logic method that reads the enum state and acts accordingly
        public static void ProcessOrder(Order order)
        {
            Console.WriteLine($"[SYSTEM] Checking processing requirements for Order #{order.OrderId}...");

            // EXPLANATION CRUCIAL TIP: 
            // If you type "switch (order.Status)" inside Visual Studio and hit Enter twice,
            // the IDE will automatically generate every single enum case for you!
            switch (order.Status)
            {
                case OrderStatus.Pending:
                    Console.WriteLine("📦 Action Required: Print shipping label and pack the items.");
                    break;

                case OrderStatus.Processing:
                    Console.WriteLine("🏭 Action Required: Items are currently being assembled in the warehouse.");
                    break;

                case OrderStatus.Shipped:
                    Console.WriteLine("🚚 Action Required: Package is with the courier. Track telemetry data.");
                    break;

                case OrderStatus.Delivered:
                    Console.WriteLine("✅ Action Required: Order complete. Send confirmation email to customer.");
                    break;

                case OrderStatus.Cancelled:
                    Console.WriteLine("❌ Action Required: Release inventory allocations back to stock.");
                    break;

                default:
                    Console.WriteLine("⚠️ Unknown order state encountered.");
                    break;
            }
        }

        // =======================================================
        // NESTED ENUM & CLASS (Safe inside EnumPractice)
        // =======================================================

        // The Enum Contract: A rigid set of fixed, unchanging options
        public enum OrderStatus
        {
            Pending,    // Evaluates internally to 0
            Processing, // Evaluates internally to 1
            Shipped,    // Evaluates internally to 2
            Delivered,  // Evaluates internally to 3
            Cancelled   // Evaluates internally to 4
        }

        public class Order
        {
            public int OrderId { get; set; }
            public string ItemName { get; set; }

            // Using our custom Enum as a data type!
            public OrderStatus Status { get; set; }

            public Order(int id, string itemName, OrderStatus initialStatus)
            {
                OrderId = id;
                ItemName = itemName;
                Status = initialStatus;
            }

            public void DisplayOrderSummary()
            {
                // Explaining Castings:
                // Status gives us the human-readable text ("Pending")
                // (int)Status casts it to expose the hidden backend database index number (0)
                Console.WriteLine($"Order #{OrderId}: {ItemName} | Status: {Status} (DB Numeric Value: {(int)Status})");
            }
        }
    }
}