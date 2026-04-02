using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hafta5_Odev
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IleriYazdir(5, 1);
            Console.WriteLine("\n");

            int[] arr = { 10, 20, 30, 40 };
            DiziYazdir(arr, 0);

            string isim = "Ahmet";
            Console.WriteLine();
            TersCevir(isim, isim.Length - 1);
            Console.WriteLine("\n");

            Console.WriteLine($"Toplam: {BasamakToplami(1234)}");
        }
        static void IleriYazdir(int n, int current)
        {
            if (current > n) return;
            Console.Write(current + " ");
            IleriYazdir(n, current + 1);
        }

        static void DiziYazdir(int[] dizi, int index)
        {
            if (index == dizi.Length) return;
            Console.WriteLine(dizi[index]);
            DiziYazdir(dizi, index + 1);
        }

        static void TersCevir(string metin, int index)
        {
            if (index < 0) return;
            Console.Write(metin[index]);
            TersCevir(metin, index - 1);
        }

        static int BasamakToplami(int sayi)
        {
            if (sayi == 0) return 0;
            return (sayi % 10) + BasamakToplami(sayi / 10);
        }
    }
}
