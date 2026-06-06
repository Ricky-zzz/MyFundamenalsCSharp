using System;
using System.Collections.Generic;
using System.Text;

namespace MyFundamenals.Samples
{
    internal class StringMethods
    {
        public static void Run()
        {
            string fullname = "Nathan Nat";
            string phone = "094-56034-250";

            string username = fullname.Insert(0, "Mr.");

            string UfullName = fullname.ToUpper();
            string LfullName = fullname.ToLower();

            Console.WriteLine(UfullName);
            Console.WriteLine(LfullName);
            Console.WriteLine(username);
            Console.WriteLine(fullname.Length);

            phone = phone.Replace("-", "");

            // substringing
            string firstname = fullname.Substring(0, 6);
            string lastname = fullname.Substring(7);
            // string lastname = fullname[7..10]; // "Nat" also an alternative
            Console.WriteLine(firstname);
            Console.WriteLine(lastname);

            Console.WriteLine(phone);

            Console.ReadLine();
        }
    }
}
