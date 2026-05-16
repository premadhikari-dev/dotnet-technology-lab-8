using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab8prem
{
    class Question1
    {
        static void Main()
        {
            Console.Write("Enter size of array: ");
            int n = int.Parse(Console.ReadLine());

            int[] arr = new int[n];

            Console.WriteLine("Enter elements:");

            for (int i = 0; i < n; i++)
            {
                arr[i] = int.Parse(Console.ReadLine());
            }

            var result = from num in arr
                         where num % 2 != 0 && num % 3 == 0
                         select num;

            Console.WriteLine("Odd numbers divisible by 3 are:");

            foreach (var x in result)
            {
                Console.WriteLine(x);
            }

            Console.ReadKey();
        }
    }

}
