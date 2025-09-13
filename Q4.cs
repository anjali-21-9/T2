using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T2
{
    internal class Q4
    {
        static void Main(string[] args)
        {

            Console.Write("Enter first number (A): ");
            int A = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter second number (B): ");
            int B = Convert.ToInt32(Console.ReadLine());


            Console.WriteLine("\n=== Arithmetic Operations ===");
            Console.WriteLine("A + B = " + (A + B));
            Console.WriteLine("A - B = " + (A - B));
            Console.WriteLine("A * B = " + (A * B));
            Console.WriteLine("A / B = " + ((float)A / B));
            Console.WriteLine("A % B = " + (A % B));


            Console.WriteLine("\n=== Relational Operations ===");
            Console.WriteLine("A == B: " + (A == B));
            Console.WriteLine("A != B: " + (A != B));
            Console.WriteLine("A > B: " + (A > B));
            Console.WriteLine("A < B: " + (A < B));
            Console.WriteLine("A >= B: " + (A >= B));
            Console.WriteLine("A <= B: " + (A <= B));


            Console.WriteLine("\n=== Logical Operations ===");
            bool boolA = A > 0;
            bool boolB = B > 0;
            Console.WriteLine("A > 0 && B > 0: " + (boolA && boolB));
            Console.WriteLine("A > 0 || B > 0: " + (boolA || boolB));
            Console.WriteLine("!(A > 0): " + (!boolA));


            Console.WriteLine("\n=== Bitwise Operations ===");
            Console.WriteLine("A & B = " + (A & B));
            Console.WriteLine("A | B = " + (A | B));
            Console.WriteLine("A ^ B = " + (A ^ B));
            Console.WriteLine("~A = " + (~A));
            Console.WriteLine("A << 1 = " + (A << 1));
            Console.WriteLine("B >> 1 = " + (B >> 1));


            Console.WriteLine("\n=== Assignment Operations ===");
            int x = A;
            x += B;
            Console.WriteLine("A += B: " + x);

            x = A;
            x -= B;
            Console.WriteLine("A -= B: " + x);

            x = A;
            x *= B;
            Console.WriteLine("A *= B: " + x);

            x = A;
            x /= B;
            Console.WriteLine("A /= B: " + x);
            Console.WriteLine("\n=== Data Types Demo ===");
            double d = A + 0.5;
            float f = B + 0.3f;
            char ch = 'C';
            string name = "anjali";
            bool result = (A + B) > 100;

            Console.WriteLine("Double value: " + d);
            Console.WriteLine("Float value: " + f);
            Console.WriteLine("Char value: " + ch);
            Console.WriteLine("String value: " + name);
            Console.WriteLine("Boolean result (A + B > 100): " + result);
            Console.ReadLine();
        }

    }
}
