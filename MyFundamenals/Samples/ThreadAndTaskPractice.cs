using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace MyFundamenals.Samples
{
    internal class ThreadAndTaskPractice
    {
        public static void Run()
        {
            // Set console to UTF-8 to support icons properly
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== STARTING PARALLEL CHECKOUT PROCESS ===");
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            // 🚀 APPROACH A: Modern Industry Standard using Tasks (Recommended)
            // We spin up these tasks simultaneously. They run in the background on different threads.
            Task invoiceTask = Task.Run(() => GenerateInvoicePDF());
            Task smsTask = Task.Run(() => SendConfirmationSMS());
            Task analyticsTask = Task.Run(() => LogAnalyticsInBackground());

            Console.WriteLine("\n[Main Thread] -> Checkout UI remains responsive and smooth! 🌟");
            Console.WriteLine("[Main Thread] -> Waiting for all background tasks to complete...\n");

            // 🛑 CRUCIAL: Just like Thread.Join(), Task.WaitAll stops the Main thread 
            // from exiting until ALL background tasks are 100% finished.
            Task.WaitAll(invoiceTask, smsTask, analyticsTask);

            stopwatch.Stop();
            Console.WriteLine("\n=== CHECKOUT PROCESS COMPLETE ===");
            Console.WriteLine($"Total Execution Time: {stopwatch.ElapsedMilliseconds} ms");
            Console.WriteLine("(Notice how the entire process took only ~3 seconds total instead of 6 seconds!)");

            Console.ReadKey();
        }

        // =======================================================
        // SIMULATED ENTERPRISE WORKER OPERATIONS
        // =======================================================

        public static void GenerateInvoicePDF()
        {
            Console.WriteLine("📄 [Task 1] PDF Generator started...");
            // Simulate heavy calculation/rendering work by freezing this specific background thread
            Thread.Sleep(3000);
            Console.WriteLine("📄 [Task 1] ✅ Invoice PDF successfully compiled!");
        }

        public static void SendConfirmationSMS()
        {
            Console.WriteLine("📱 [Task 2] SMS Gateway API handshake initialized...");
            Thread.Sleep(2000); // Simulate network latency waiting for a telecom API response
            Console.WriteLine("📱 [Task 2] ✅ Gateway Response: SMS successfully pushed to network infrastructure.");
        }

        public static void LogAnalyticsInBackground()
        {
            Console.WriteLine("📊 [Task 3] Writing behavioral metadata to telemetry server...");
            Thread.Sleep(1000); // Simulate a database write operation
            Console.WriteLine("📊 [Task 3] ✅ Cloud Database log updated.");
        }
    }
}