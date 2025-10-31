using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CheckPrime
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Enter  a number");
            int number = int.Parse(Console.ReadLine());

            bool Prime = true;

            if (number <= 1)
            {
                Prime = false;
            }
            else
            {
                for(int i = 2; i <= number/2; i++)
                {
                    if(number%i == 0)
                    {
                        Prime = false;
                        break;
                    }
                }
            }
            if (Prime)
            {
                Console.WriteLine($"{ number}It is a prime number");

            }
            else
            {
                Console.WriteLine($"{number} It is not a prime number");
            }

        }
    }
}
