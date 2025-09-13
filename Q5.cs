using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T2
{
    internal class Q5
    {
        static void Main(string[] args)
        {
            int[] arr = new int[5];
            int sum = 0;

            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write("Enter Element {0}: ", i);


                string? str = Console.ReadLine();
                if (!int.TryParse(str, out arr[i]))
                {
                    Console.WriteLine("Invalid input. Please enter an integer.");
                    i--;
                    continue;
                }
            }

            for (int i = 0; i < arr.Length; i++)
            {
                sum += arr[i];
            }

            Console.WriteLine("Sum of Elements: {0}", sum);
            Console.ReadLine();
        }

    }
}
