using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T2
{
    internal class Q2
    {
        static void Main(string[] args)
        {
            int a = 100;

            if (a < 20)
            {
                Console.WriteLine("a is less than 20");
            }
            else
            {
                Console.WriteLine("A is not less than 20");  // ← Missing statement-1
            }
            Console.WriteLine("value of a is : {0}", a);     // ← Missing statement-2

            Console.ReadLine();
        }

    }
}
