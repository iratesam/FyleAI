using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FyleAI.Core.Brick01_Basics
{
    internal class BasicExpenseScanner
    {
        public static void Run()
        {
            decimal[] claims = { 45.00m, 320.50m, 15.75m, 610.00m, 290.00m };
            decimal total = 0;
            int count = 0;
            foreach(decimal c in claims)
            {
                total += c;
                if(c > 250.00m)
                {
                    count += 1;
                }
            }
            Console.WriteLine("Total: " + total);
            Console.WriteLine("Count: " + count);

        }

    }
}
