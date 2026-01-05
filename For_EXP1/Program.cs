using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace For_EXP1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // In This we will check the usage of "break" and "continue" statements in "for" loop.

            for (int i = 1; i <= 10; i++)
            {
                // Using "continue" statement to skip even numbers
                if (i % 2 == 0)
                {
                    continue; // Skip the rest of the loop for even numbers
                }
                Console.WriteLine("Odd Number: " + i);
                // Using "break" statement to exit the loop when i reaches 7
                if (i == 7)
                {
                    Console.WriteLine("Reached 7, exiting the loop.");
                    break; // Exit the loop
                }
            }
        }
    }
}
