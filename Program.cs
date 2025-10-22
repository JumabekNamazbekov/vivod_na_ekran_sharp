using System;

 /*
 * Вывод на экран строки "Hello, World!".
 */

namespace vivod_na_ekran
{
    class Program
    {
        static void Main(string[] args)
        {
            //  Console.WriteLine("Hello, World!");

            string data;
            data = Console.ReadLine();

            Console.WriteLine("Привет " + data + "!!!");
        }

    }
}