/*
 * Polecenie 1. Tablica losowa i jej wydruk
 *
 * Utwórz 20-elementową tablicę liczb całkowitych i wypełnij ją losowymi liczbami z przedziału 0–9.
 * Wyświetl tablicę w dwóch wierszach: w pierwszym indeksy, w drugim wartości, wyrównane w kolumnach
 * o szerokości 3 znaków.
 * Następnie wypełnij drugą, 10-elementową tablicę liczbami od 9 do 0 (malejąco) za pomocą jednej pętli
 * i wzoru zależnego od indeksu.
 */

using System;
using System.Text;

namespace Lab02
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Część 1: 20-elementowa tablica losowa z przedziału 0–9
            const int RozmiarLosowej = 20;
            int[] tablicaLosowa = new int[RozmiarLosowej];

            for (int i = 0; i < tablicaLosowa.Length; i++)
            {
                tablicaLosowa[i] = Random.Shared.Next(0, 10);
            }

            Console.WriteLine("Tablica 20-elementowa (losowe wartości 0–9):");
            Console.Write("idx: ");
            for (int i = 0; i < tablicaLosowa.Length; i++)
            {
                Console.Write($"{i,3}");
            }
            Console.WriteLine();

            Console.Write("war: ");
            for (int i = 0; i < tablicaLosowa.Length; i++)
            {
                Console.Write($"{tablicaLosowa[i],3}");
            }
            Console.WriteLine();

            // Część 2: 10-elementowa tablica z wartościami od 9 do 0
            const int RozmiarMalejacej = 10;
            int[] tablicaMalejaca = new int[RozmiarMalejacej];

            for (int i = 0; i < tablicaMalejaca.Length; i++)
            {
                tablicaMalejaca[i] = tablicaMalejaca.Length - 1 - i;
            }

            Console.WriteLine();
            Console.WriteLine("Tablica 10-elementowa (wartości 9..0):");
            Console.Write("idx: ");
            for (int i = 0; i < tablicaMalejaca.Length; i++)
            {
                Console.Write($"{i,3}");
            }
            Console.WriteLine();

            Console.Write("war: ");
            for (int i = 0; i < tablicaMalejaca.Length; i++)
            {
                Console.Write($"{tablicaMalejaca[i],3}");
            }
            Console.WriteLine();
        }
    }
}
