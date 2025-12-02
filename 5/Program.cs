using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num1 = 7;
            int num2 = 3;


            Console.WriteLine($"{num1} + {num2} = {num1 + num2}");

            Console.WriteLine($"{num1} - {num2} = {num1 - num2}");

            Console.WriteLine($"{num1} * {num2} = {num1 * num2}");

            int quotient = num1 / num2;
            int remainder = num1 % num2;
            Console.WriteLine($"{num1} / {num2} = {quotient} 余り {remainder}");
        }
    }
}
