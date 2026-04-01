// See https://aka.ms/new-console-template for more information
using System;
using System.Collections;
using System.Collections.Generic;

class PemrosesanData
{
   public T DapatkanNilaiTerbesar<T>(T one, T two, T three)
    {
        dynamic temp = (dynamic)one;


        if (two > temp)
        {
            temp = two;
        }
        if (three > temp)
        {
            temp = three;
        }


        return temp;
    }

    public static void Main(String[] args)
    {
        PemrosesanData data = new PemrosesanData();
        Console.WriteLine(data.DapatkanNilaiTerbesar<int>(40, 00, 58));

    }
}