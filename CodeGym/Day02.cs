using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeGym
{
    internal class Day02
    {
        public static void GiaiPTBacNhat()
        {
            Console.WriteLine();
            Console.WriteLine("Giai PT Bac nhat ax + b = 0. Vui long nhap 2 so a va b");
            string? soA = Console.ReadLine();
            bool successA = double.TryParse(soA, out double a);
            string? soB = Console.ReadLine();
            bool successB = double.TryParse(soB, out double b);
            if (!successA || !successB)
            {
                Console.WriteLine("Nhap sai. vui long nhap lai");
                return;
            }
            if (a == 0)
            {
                if (b == 0)
                {
                    Console.WriteLine("PT vo so nghiem,");
                    return;
                }
                Console.WriteLine("PT vo nghiem");
                return;
            }
            double x = -b / a;
            Console.WriteLine("Pt co 1 nghiem x = " + x);
            return;
        }
        public static void ChiSoBmi()
        {
            Console.WriteLine();
            Console.WriteLine("Tinh chi so BMI. Nhap vao chieu cao va can nang cua ban.");
            Console.WriteLine("Chieu cao");
            string? chieuCao = Console.ReadLine();
            bool successChieuCao = float.TryParse(chieuCao, out float iChieuCao);
            Console.WriteLine("Can nang");
            string? canNang = Console.ReadLine();
            bool successCanNang = float.TryParse(canNang, out float iCanNang);

            if (!successCanNang || !successChieuCao || iCanNang <= 0 || iChieuCao <= 0)
            {
                Console.WriteLine("Nhap sai thong so, vui long nhap lai");
                return;
            }
            float bmi = iCanNang / (iChieuCao * iChieuCao);
            bmi = (float)Math.Round(bmi, 1);
            string textBMI = "";

            if (bmi < 18.5) {
                textBMI = "Gay"; 
            }
            else if (bmi < 25)
            {
                textBMI = "Binh thuong";
            }
            else if (bmi < 30)
            {
                textBMI = "Hoi beo";
            }
            else { 
            textBMI = "Beo Phi"; }

            Console.WriteLine("Chi so BMI cua ban la " + bmi +". Tinh trang: " + textBMI);
        }
    }
}
