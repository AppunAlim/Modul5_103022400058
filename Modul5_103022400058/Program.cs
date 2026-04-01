// See https://aka.ms/new-console-template for more information
using System;
using System.Collections;
using System.Collections.Generic;

internal class Program
{
    public 
        class SimpleDataBase<T>
    {
        List<T> storedData;
        List<DateTime> inputDates;

        public SimpleDataBase()
        {
            storedData = new List<T>();
            inputDates = new List<DateTime>();
        }
       public void addNewData(T data)
        {
            storedData.Add(data);
            DateTime now = DateTime.Now;
            inputDates.Add(now);
        }
        
       public void printAllData()
        {
            for (int i = 0; i < storedData.Count; i++)
            {
                Console.WriteLine("Data " + (i + 1) + " berisi " + storedData[i] + ", yang di simpan pada waktu UTC : " + inputDates[i]);
            }
        }
    }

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
}

    public static void Main(string[] args)
    {
        PemrosesanData pd = new PemrosesanData();
        Console.WriteLine(pd.DapatkanNilaiTerbesar<int>(40, 00, 58));

        SimpleDataBase<int> data = new SimpleDataBase<int>();

        data.addNewData(40);
        data.addNewData(00);
        data.addNewData(58);

        data.printAllData();
    }
}
