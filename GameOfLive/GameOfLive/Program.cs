using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data.SqlTypes;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace GameOfLive
{
    internal class Program
    {
        static void Main(string[] args)
        {

            testEsintisi();
            //kullanici();
            Basla();

        }
        static void testEsintisi()
        {
            mevcutNesil[8, 7]++;
            mevcutNesil[8, 8]++;
            mevcutNesil[8, 9]++;
            mevcutNesil[7, 9]++;
            mevcutNesil[6, 8]++;
            
        }
        static int boyut = 32;
        static int gorunen = 16;
        static int[,] mevcutNesil = new int[boyut, boyut];
        static int[,] gelecekNesil = new int[boyut, boyut];
        static void Basla()
        {
            Console.WriteLine("*-*-*-*-* GameOfLive *-*-*-*-*");

             // +

            for (int satirbakan = 0; satirbakan < boyut; satirbakan++)
            {
                for (int sutunabakan = 0; sutunabakan < boyut; sutunabakan++)
                {
                    nesilKontrol(satirbakan, sutunabakan); // +
                }
            }
            while (true)
            {
                Console.Clear();
                for (int i = 0; i < gorunen; i++)
                {
                    for (int j = 0; j < gorunen; j++)
                    {
                        if (mevcutNesil[i, j] == 0)
                        {
                            Console.Write("-" + " "); // + ?

                        }
                        else
                            Console.Write("# ");


                    }
                    Console.WriteLine();
                }
                ;

                for (int satir = 0; satir < boyut; satir++)
                {
                    for (int sutun = 0; sutun < boyut; sutun++)
                    {
                        int SekizAdetKomsuyuKontrolEdenDegisken = nesilKontrol(satir, sutun);

                        gelecekNesilMetot(satir, sutun);




                    }

                }
                for (int i = 0; i < boyut; i++)
                {
                    for (int j = 0; j < boyut; j++)
                    {
                        mevcutNesil[i, j] = gelecekNesil[i, j];
                    }

                }
                
                Thread.Sleep(1000);

                




            }
        }
        static void kullanici()
        {
            Console.WriteLine("kac adet canlı hücre oldugunu gir: ");
            int canlisayi = int.Parse(Console.ReadLine());
            for (int erdem = 0; erdem < canlisayi; erdem++)
            {
                Console.WriteLine("canlı hücrenin x değerini giriniz ");
                int canliX = int.Parse(Console.ReadLine())+1;
                Console.WriteLine("canlı hücrenin y değerini giriniz ");
                int canliY = int.Parse(Console.ReadLine())+1;

                if (canliX <= boyut && canliX >=1 && canliY <= boyut && canliY >= 1)
                {
                    mevcutNesil[canliX, canliY]++;
                }
      
            }
            
        }


        //static void suankiNesilMetot()
        //{
        //    //int kullan

        //    for (int i = 0; i < boyut; i++)
        //    {
        //        for (int j = 0; j < boyut; j++)
        //        {
        //            mevcutNesil[i, j] = 0;
        //            if (mevcutNesil[])
        //            {
        //                mevcutNesil[i,j]++;

        //            }



        //            if (mevcutNesil[i, j] == 0)
        //            {

        //            }
        //            Console.WriteLine();
        //        }
        //    }

        //}
        static void gelecekNesilMetot(int kordinatX, int kordinatY)
        {

            if (nesilKontrol(kordinatX, kordinatY) < 2)
            {

                gelecekNesil[kordinatX, kordinatY] = 0;
            }
            else if (nesilKontrol(kordinatX, kordinatY) > 3)
            {

                gelecekNesil[kordinatX, kordinatY] = 0;
            }
            else if (nesilKontrol(kordinatX, kordinatY) == 3)
            {
                 gelecekNesil[kordinatX, kordinatY] = 1;
            }
            else
            {
                gelecekNesil[kordinatX,kordinatY] = mevcutNesil[kordinatX,kordinatY];
            }


        }
        static int nesilKontrol(int x, int y)
        {
            int birhucreninEtrafindakicanlihucreSayisininsayaci = 0;
            int basX = Math.Max(0, x - 1);
            int bitX = Math.Min(boyut - 1, x + 1);
            int basY = Math.Max(0, y - 1);
            int bitY = Math.Min(boyut - 1, y + 1);

            for (int satirincevresinebakan = basX; satirincevresinebakan <= bitX; satirincevresinebakan++)
            {
                for (int sutununcevresinebakan = basY; sutununcevresinebakan <= bitY; sutununcevresinebakan++)
                {

                    if (mevcutNesil[satirincevresinebakan, sutununcevresinebakan] == 1)
                    {
                        birhucreninEtrafindakicanlihucreSayisininsayaci++;
                    }
                }
            }
            if ( mevcutNesil[x, y]==1)
            {
                birhucreninEtrafindakicanlihucreSayisininsayaci--;
            }

            return birhucreninEtrafindakicanlihucreSayisininsayaci;




        }


    }
}
