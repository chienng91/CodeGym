using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeGym
{
    internal class Day04
    {
        public static void Swap(int a, int b)
        {
            int temp = a;
            a = b;
            b = temp;
            Console.WriteLine("A = " + a);
            Console.WriteLine("B = " + b);
        }
        public static void Example()
        {
            int a = 4;
            int b = 5;
            Swap(a, b);
            
        }

        public static void Swap2(int[] a, int[] b)
        {
            int[] temp = a;
            a = b; 
            b = temp;
        }
        public static void Example2()
        {
            int[] arr1 = new int[] { 1,2,3, 4};
            int[] arr2 = new int[] { 5, 6, 7, 8};
            Swap2(arr1, arr2);
            for (int i = 0; i < arr1.Length; i++)
            {
                Console.WriteLine(arr1[i]);
            }
        }
        public static void ABC(int[] a)
        {
            a[1] += 5;
        }

        public static void Example3()
        {
            int[] arr = new int[] { 1, 2, 3 };
            ABC(arr);

            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine(arr[i]);
            }
        }
    }
}

