/*
 * Polecenie 5. Zamiana i sortowanie trzech liczb
 *
 * Napisz metodę void Zamien(ref int a, ref int b), a następnie – wykorzystując ją – metodę
 * void Sortuj3(ref int x, ref int y, ref int z), która porządkuje trzy zmienne rosnąco.
 * Sprawdź w debugerze (F11), że wewnątrz metody zmieniają się oryginalne zmienne z Main.
 * Co się stanie, gdy usuniesz słowa ref?
 */

using System;
using System.Text;

namespace Lab03
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            int x = 42, y = 7, z = 19;
            Console.WriteLine($"Przed sortowaniem: x = {x}, y = {y}, z = {z}");

            Sortuj3(ref x, ref y, ref z);

            Console.WriteLine($"Po Sortuj3(ref):   x = {x}, y = {y}, z = {z}");

            // Demonstracja dodatkowego zestawu danych
            int a = 100, b = -5, c = 100;
            Console.WriteLine();
            Console.WriteLine($"Drugi test przed:  a = {a}, b = {b}, c = {c}");
            Sortuj3(ref a, ref b, ref c);
            Console.WriteLine($"Drugi test po:     a = {a}, b = {b}, c = {c}");

            Console.WriteLine();
            Console.WriteLine("Co się stanie po usunięciu słowa kluczowego ref?");
            Console.WriteLine("Argumenty typu int byłyby przekazywane przez wartość (kopię).");
            Console.WriteLine("Metody Zamien oraz Sortuj3 modyfikowałyby wyłącznie swoje lokalne kopie,");
            Console.WriteLine("a oryginalne zmienne w metodzie Main pozostałyby niezmienione.");
        }

        static void Zamien(ref int a, ref int b)
        {
            int temp = a;
            a = b;
            b = temp;
        }

        static void Sortuj3(ref int x, ref int y, ref int z)
        {
            if (x > y) Zamien(ref x, ref y);
            if (y > z) Zamien(ref y, ref z);
            if (x > y) Zamien(ref x, ref y);
        }
    }
}
