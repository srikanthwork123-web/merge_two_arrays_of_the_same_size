using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace merge_two_arrays_of_the_same_size
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int i = 0;
            int j = 0;
            int[] arr1 = new int[5] { 5, 15, 17, 14, 1 };
            int[] arr2 = new int[5] { 7, 15, 9, 8, 3 };
            int[] merged = new int[arr1.Length + arr2.Length];
            for (i = 0, j = 0; i < 5; i++)
            {
                merged[j++] = arr1[i];
            }
            for (i = 0; i < 5; i++)
            {
                merged[j++] = arr2[i];
            }
            Console.WriteLine("Elements of merged array ");
            for (i = 0; i < 10; i++)
            {
                Console.Write(merged[i] + " ");
            }
            Console.ReadLine();
        }
    }
}
/* output:

Elements of merged array
5 15 17 14 1 7 15 9 8 3
*/