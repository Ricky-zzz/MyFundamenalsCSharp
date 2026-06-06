using System;

namespace MyFundamenals.Samples
{
    internal class GetSetPractice
    {
        public static void Run()
        {
            // 1. Create an account with a starting balance
            BankAccount account = new BankAccount("Juan Dela Cruz", 1000.00);

            Console.WriteLine($"--- Initial Account Details ---");
            Console.WriteLine($"Owner: {account.AccountOwner}");
            Console.WriteLine($"Balance: ₱{account.Balance}");
            Console.WriteLine($"Status: {account.AccountStatus}");

            Console.WriteLine("\n--- Testing Setters & Protection ---");

            // ❌ Attempt 1: Try to set a negative balance directly
            // account.Balance = -500; // COMPILER ERROR! 'set' is private. The outside world can't touch it.

            // ✅ Try to modify the owner's name with invalid empty strings
            account.AccountOwner = ""; // Setter catches this and rejects it!

            // ✅ Try to modify the name to something valid
            account.AccountOwner = "Juan D. Cruz"; // Works!

            // 2. Perform safe transactions via methods
            account.Deposit(500);    // Safe deposit
            account.Withdraw(2000);  // Overdraft safety check triggers here!

            Console.WriteLine("\n--- Final Account Summary ---");
            Console.WriteLine($"Owner: {account.AccountOwner}");
            Console.WriteLine($"Current Balance: ₱{account.Balance}");
            Console.WriteLine($"Status: {account.AccountStatus}");

            // 2. TESTING YOUR AUTO-PROPERTY + PRIVATE SET
            // =======================================================
            Console.WriteLine($"--- Auto-Property Car Practice ---");

            Car myCar = new Car("Civic Type R");
            Console.WriteLine($"Initial Car Model: {myCar.Model}");

            // ❌ Attempting direct modification will now fail to compile:
            // myCar.Model = "GR Yaris"; // ERROR: The setter is private!

            // ✅ The only allowed way to update the model from the outside world:
            myCar.RequestModelChange("GR Yaris");
            Console.WriteLine($"Current Car Model: {myCar.Model}");

            Console.ReadKey();
        }

        class Car
        {
            // 🔒 Read-only to the outside world, mutable only from within this class
            public string Model { get; private set; }

            // Constructor initializing the property
            public Car(string model)
            {
                Model = model;
            }

            // 🛠️ The single entry point method required to change the model name
            public void RequestModelChange(string newModel)
            {
                if (string.IsNullOrWhiteSpace(newModel))
                {
                    Console.WriteLine("❌ ERROR: Cannot change model to a blank or empty name!");
                    return;
                }

                // Internal assignment is allowed because the 'private set' lives here
                Model = newModel;
                Console.WriteLine($"🔄 INTERNAL LOG: Model change request approved.");
            }
        }

        // =======================================================
        // NESTED CLASS (Safe inside GetSetPractice)
        // =======================================================
        class BankAccount
        {
            // Backing fields for raw, sensitive data
            private string accountOwner = string.Empty;
            private double balance;

            // Constructor
            public BankAccount(string owner, double initialBalance)
            {
                AccountOwner = owner;

                // Ensure initial balance isn't negative right at the start
                if (initialBalance >= 0)
                {
                    balance = initialBalance;
                }
            }

            // USE CASE 1: Data Validation & Trimming via Get/Set
            public string AccountOwner
            {
                get { return accountOwner; }
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        Console.WriteLine("⚠️ WARNING: Owner name cannot be blank! Change rejected.");
                    }
                    else
                    {
                        accountOwner = value.Trim(); // Automatically cleans up accidental spaces
                    }
                }
            }

            // USE CASE 2: Read-Only Encapsulation (Private Set)
            // The outside world can see the balance, but CANNOT rewrite it directly.
            public double Balance
            {
                get { return balance; }
                private set { balance = value; }
            }

            // USE CASE 3: Computed/Derived Property (No Backing Field!)
            // It calculates the status automatically on the fly based on the current balance.
            public string AccountStatus
            {
                get
                {
                    if (balance <= 0) return "⚠️ Overdrawn / Locked";
                    if (balance < 500) return "🔸 Low Balance Warning";
                    return "✅ Active / Healthy";
                }
            }

            // Public Methods to safely alter the private-set balance
            public void Deposit(double amount)
            {
                if (amount > 0)
                {
                    Balance += amount; // Internal changes are allowed because 'private set' lives here
                    Console.WriteLine($"Successfully deposited: ₱{amount}");
                }
            }

            public void Withdraw(double amount)
            {
                if (amount > balance)
                {
                    Console.WriteLine($"❌ TRANSACTION DENIED: Insufficient funds to withdraw ₱{amount}.");
                }
                else if (amount > 0)
                {
                    Balance -= amount;
                    Console.WriteLine($"Successfully withdrew: ₱{amount}");
                }
            }
        }
    }
}