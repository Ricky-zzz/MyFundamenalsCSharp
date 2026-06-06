using System;

namespace MyFundamenals.Samples
{
    internal class GenericsPractice
    {
        public static void Run()
        {
            // Set console to UTF-8 to support icons properly
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("--- 1. API Response Wrapping a String ---");
            // Imagine an API endpoint that just sends back a token string on login
            ApiResponse<string> loginResponse = new ApiResponse<string>(true, "Login Successful", "JWT-TOKEN-XYZ-123");
            loginResponse.DisplayDataPacket();


            Console.WriteLine("\n--- 2. API Response Wrapping an Integer Array ---");
            // Imagine an API endpoint returning a list of system status codes
            int[] errorCodes = { 401, 403, 404 };
            ApiResponse<int[]> statusResponse = new ApiResponse<int[]>(false, "System Access Errors Detected", errorCodes);
            statusResponse.DisplayDataPacket();


            Console.WriteLine("\n--- 3. API Response Wrapping a Custom Object ---");
            // Imagine fetching a profile from the database and wrapping it
            UserProfile userProfile = new UserProfile("Reily", "Developer Intern");

            // 🚀 The same class handles our custom type flawlessly!
            ApiResponse<UserProfile> profileResponse = new ApiResponse<UserProfile>(true, "Profile loaded successfully", userProfile);
            profileResponse.DisplayDataPacket();

            Console.ReadKey();
        }

        // =======================================================
        // NESTED GENERIC CLASS & MODELS
        // =======================================================

        /// <summary>
        /// A generic API container packet.
        /// The <TData> placeholder means: "Tell me what data type this holds when you instantiate it."
        /// can be simply <T> or u can name it
        /// </summary>
        public class ApiResponse<TData>
        {
            public bool IsSuccess { get; set; }
            public string Message { get; set; }

            // 🛡️ Type-safe property! Its type adapts dynamically based on <TData>
            public TData Data { get; set; }

            public ApiResponse(bool isSuccess, string message, TData data)
            {
                IsSuccess = isSuccess;
                Message = message;
                Data = data;
            }

            public void DisplayDataPacket()
            {
                Console.WriteLine($"[API Status] -> Success: {IsSuccess} | Message: {Message}");

                // If the data inside is an array, let's print it nicely
                if (Data is Array arrayData)
                {
                    Console.Write("Data Content (Array): [ ");
                    foreach (var element in arrayData)
                    {
                        Console.Write(element + " ");
                    }
                    Console.WriteLine("]");
                }
                else
                {
                    // Calls ToString() on whatever object TData happens to be
                    Console.WriteLine($"Data Content: {Data}");
                }
                Console.WriteLine(new string('-', 45));
            }
        }

        // Sample domain model to wrap inside our Generic class
        public class UserProfile
        {
            public string Name { get; set; }
            public string Role { get; set; }

            public UserProfile(string name, string role)
            {
                Name = name;
                Role = role;
            }

            // Overriding ToString so it prints beautifully inside our generic class handler
            public override string ToString()
            {
                return $"👤 User: {Name} (Position: {Role})";
            }
        }
    }
}