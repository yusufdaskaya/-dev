using System;

namespace SayiTahminOyunu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int sayı = rnd.Next(1, 101);
            int hak = 5;
            bool sayıtah = false;


            while (hak > 0)
            {
                Console.Write("sayıyı tahmin et: ");
                int tahmin = Convert.ToInt32(Console.ReadLine());
                hak--;

                if (tahmin == sayı)
                {
                    Console.WriteLine("daoğru tahmn");
                    sayıtah = true;
                    break;
                }
                else if (tahmin < sayı)
                {
                    Console.WriteLine(" Daha büyük bir sayı gir.");
                }
                else
                {
                    Console.WriteLine(" Daha küçük bir sayı gir.");
                }

                Console.WriteLine("Kalan hak: " + hak);
                Console.WriteLine();
            }

            if (!sayıtah)
            {
                Console.WriteLine(" Hakkınız bitti!");
                Console.WriteLine("Tutulan sayı: " + sayı);
            }

            Console.ReadLine();


            //for (int i = 1; i < 7; i++)
            //{
            //    for (int j = 1; j <= i; j++)
            //    {
            //        Console.Write("*"); 
            //    }
            //    Console.WriteLine();
            //}
            //  ---------------------------------------------------------------------------
            //for (int i = 1; i < 8; i++)
            //{
            //    if(i==1 || i == 7)
            //    {
            //        Console.WriteLine("***********");
            //    }
            //    else
            //    {
            //        Console.Write("*");
            //        for (int j = 0; j < 9; j++)
            //        {
            //            Console.Write(" ");
            //        }
            //        Console.WriteLine("*");
            //    }
            //}

            //int bosluk = 5;

            //for (int i = 1; i < 12; i+=2)
            //{
            //    for (int j = bosluk; j >0; j--)
            //    {
            //        Console.Write(" ");
            //    }
            //    for (int k = i; k >0; k--)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //    bosluk -= 1;
            //}
            //---------------------------------------------------------------------------
            //for (int i = 1; i < 11; i++)
            //{
            //    for (int j = 1; j < 11; j++)
            //    {
            //        Console.Write($"{j}x{i}={i*j}\t");
            //    }
            //    Console.WriteLine();
            //}

        }
    }
}