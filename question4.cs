using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab8prem
{
    class Question4
    {
        static void Main()
        {
            Console.Write("Enter size of array: ");
            int n = int.Parse(Console.ReadLine());

            int[] arr = new int[n];

            Console.WriteLine("Enter numbers:");

            for (int i = 0; i < n; i++)
            {
                arr[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Sum = " + arr.Sum());
            Console.WriteLine("Average = " + arr.Average());
            Console.WriteLine("Maximum = " + arr.Max());
            Console.WriteLine("Minimum = " + arr.Min());
            Console.WriteLine("Count = " + arr.Count());

            Console.ReadKey();
        }
    }
}
