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

    class Program
    {
        static void Main(string[] args)
        {
            HaloGeneric sapa = new HaloGeneric();

            Console.Write("Masukkan nama panggilan: ");

            string namaInput = Console.ReadLine();

            sapa.SapaUser(namaInput);

            Console.ReadLine();

        }
    }
}
