using System;

namespace TP_Modul5_103022430001
{
    public class HaloGeneric
    {
        public void SapaUser<T>(T input)
        {
            Console.WriteLine($"Halo user {input}");
        }
    }



    public class DataGeneric<T>
    {
        private T data;

        public DataGeneric(T data)
        {
            this.data = data;
        }

        public void PrintData()
        {
            Console.WriteLine($"Data yang tersimpan adalah: {this.data}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            HaloGeneric sapa = new HaloGeneric();

            Console.Write("Masukkan nama panggilan: ");

            string namaInput = Console.ReadLine();

            sapa.SapaUser(namaInput);

            string nimPraktikan = "103022430001";

            DataGeneric<string> dataObj = new DataGeneric<string>(nimPraktikan);

            dataObj.PrintData();

            Console.ReadKey();
        }
    }
}
