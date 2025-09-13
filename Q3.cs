using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T2
{
    internal class Q3
    {
        static void Main(string[] args)
        {
            string firstName = "John";
            string lastName = "Doe";

            Console.WriteLine("Name: " + firstName + " " + lastName);

            Console.WriteLine("Please enter a new first name:");
            string? inputFirstName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(inputFirstName))
            {
                firstName = inputFirstName;
            }

            Console.WriteLine("Please enter a new last name:");
            string? inputLastName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(inputLastName))
            {
                lastName = inputLastName;
            }

            Console.WriteLine("New name: " + firstName + " " + lastName);

            Console.ReadLine();
        }

    }
}
