using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeGym
{
    class Day01
    {
        public static void HelloWorld()
        {
            Console.WriteLine();
            Console.WriteLine("Hay nhap ten cua ban");
            string? name = Console.ReadLine();
            Console.WriteLine("Xin chao: " + name);
        }
        public static void ExchangeMoney()
        {
            Console.WriteLine();
            Console.WriteLine("Xin nhap so $ muon quy doi:");
            string? money = Console.ReadLine();
            bool success = float.TryParse(money, out float dollar);
            if (!success)
            {
                Console.WriteLine("Nhap sai. vui long nhap lai");
                return;
            }
            float vnd = dollar * 23000;
            Console.WriteLine("${0} doi duoc {1} VND", dollar, vnd);
        }
    }
}
