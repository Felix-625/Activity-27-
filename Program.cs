using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity_27
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int row;
            // Ask user to enter how many row
            Console.Write("Enter a number of row: ");
            row = int.Parse(Console.ReadLine());
            int num = 1; // declare num = 1

            for (int i = 1; i <= row; i++)
            {
                for (int j = 1; j <= i; j++)
                { 
                    Console.Write($"{num} ");
                    num++;
                }
                    Console.WriteLine();
            }

        }
    }
}
