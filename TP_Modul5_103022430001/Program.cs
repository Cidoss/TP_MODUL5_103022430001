using System;
namespace TP_Modul5_103022430001
{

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
            string nimPraktikan = "103022430001";

            DataGeneric<string> dataObj = new DataGeneric<string>(nimPraktikan);

            dataObj.PrintData();

            Console.ReadKey();
        }
    }
}
