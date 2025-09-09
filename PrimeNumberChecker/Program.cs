using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeNumberChecker
{
    internal class Program
    {
        static void Main(string[] args)
        {

            for (int i = 1; i <= 1000; i++)
            {
                if (PrimeChecker(i))
                {
                    Console.WriteLine($"{i} is a prime number");
                }
            }
        }

        static bool PrimeChecker(int num)
        {
            if (num < 2)
            {
                return false;
            }


            for (int i = 2; i < (int)Math.Sqrt(num); i++)
            {
                if (num % i == 0)
                {
                    return false;
                }
            }
            return true;
        }
    }
}