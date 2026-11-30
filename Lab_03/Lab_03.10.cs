/*
 * Polecenie 10. Rekurencja krok po kroku
 *
 * Przepisz metody Silnia i Nwd z listingów 3.7–3.8. Ustaw punkt przerwania na pierwszej linii
 * metody Silnia, wywołaj Silnia(5) i wykonuj program klawiszem F11. Obserwuj okno Stos wywołań
 * i okno Locals. Zapisz kolejne wartości n przy wchodzeniu i wartości zwracane przy wychodzeniu z rekurencji.
 * Dla jakiego n wynik Silnia(n) typu long przestaje być poprawny?
 * Napisz wersję zwracającą System.Numerics.BigInteger i oblicz 100!.
 */

using System;
using System.Numerics;
using System.Text;

namespace Lab03
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // 1. Przebieg rekurencji Silnia(5) oraz Nwd
            Console.WriteLine($"Silnia(5) = {Silnia(5)}");
            Console.WriteLine($"Nwd(84, 30) = {Nwd(84, 30)}");

            Console.WriteLine();
            Console.WriteLine("Wizualizacja stosu wywołań dla Silnia(5):");
            SilniaZSladem(5, 0);

            // 2. Sprawdzenie, od jakiego n typ long przestaje być poprawny
            Console.WriteLine();
            Console.WriteLine("Sprawdzanie granicy poprawności typu long dla silni:");
            long silniaLong = 1;
            int bledneN = -1;

            for (int n = 1; n <= 25; n++)
            {
                try
                {
                    checked
                    {
                        silniaLong *= n;
                    }
                    Console.WriteLine($"  {n,2}! (long) = {silniaLong}");
                }
                catch (OverflowException)
                {
                    bledneN = n;
                    Console.WriteLine($"  {n,2}! -> PRZEPEŁNIENIE typu long (OverflowException w trybie checked)!");
                    break;
                }
            }

            Console.WriteLine($"Wniosek: Wynik Silnia(n) typu long przestaje być poprawny od n = {bledneN}.");

            // 3. Wersja BigInteger i obliczenie 100!
            Console.WriteLine();
            BigInteger silnia100 = SilniaBig(100);
            Console.WriteLine($"100! (System.Numerics.BigInteger, liczba cyfr: {silnia100.ToString().Length}):");
            Console.WriteLine(silnia100);
        }

        // Listing 3.7: Silnia rekurencyjnie
        static long Silnia(int n)
        {
            if (n <= 1)
            {
                return 1;
            }
            return n * Silnia(n - 1);
        }

        // Listing 3.8: NWD rekurencyjnie (algorytm Euklidesa)
        static int Nwd(int a, int b) => b == 0 ? a : Nwd(b, a % b);

        // Pomocnicza wersja prezentująca wchodzenie i wychodzenie z rekurencji
        static long SilniaZSladem(int n, int glebokosc)
        {
            string wciecie = new string(' ', glebokosc * 2);
            Console.WriteLine($"{wciecie}-> wejście: Silnia({n})");

            if (n <= 1)
            {
                Console.WriteLine($"{wciecie}<- przypadek bazowy zwraca 1");
                return 1;
            }

            long podwynik = SilniaZSladem(n - 1, glebokosc + 1);
            long wynik = n * podwynik;
            Console.WriteLine($"{wciecie}<- powrót z Silnia({n}): {n} * {podwynik} = {wynik}");
            return wynik;
        }

        static BigInteger SilniaBig(int n)
        {
            if (n < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(n), "Argument silni nie może być ujemny.");
            }
            if (n <= 1)
            {
                return BigInteger.One;
            }
            return n * SilniaBig(n - 1);
        }
    }
}
