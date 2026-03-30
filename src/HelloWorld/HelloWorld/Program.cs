using System;
using HelloLib; // Memanggil namespace dari library sebelah

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Buat objek dari class HelloPrinter yang ada di HelloLib
            HelloPrinter printer = new HelloPrinter();

            // 2. Panggil method SayHello dan masukkan pesan yang kamu mau
            printer.SayHello("Dunia C#!"); 
            
            // Opsional: Biar terminal tidak langsung tertutup
            Console.WriteLine("\nTekan tombol apa saja untuk keluar...");
            Console.ReadKey();
        }
    }
}