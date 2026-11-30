/*
 * Polecenie 19. Liczby doskonałe i NWD
 *
 * Wyświetl wszystkie liczby doskonałe mniejsze od 10 000 (liczba doskonała jest równa sumie swoich
 * dzielników właściwych, np. 6 = 1 + 2 + 3). Policz, ile iteracji pętli wewnętrznej wykonał program,
 * i zaproponuj modyfikację, która zmniejszy tę liczbę (wystarczy sprawdzać dzielniki do √n).
 * Wczytaj dwie liczby naturalne i wyznacz ich największy wspólny dzielnik algorytmem Euklidesa
 * (wersja z resztą z dzielenia) w pętli while.
 */

using System;
using System.Text;

namespace Lab01
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            const int Limit = 10_000;

            // --- Część 1A: Wersja podstawowa (sprawdzanie dzielników do n / 2) ---
            long iteracjePodstawowe = 0;
            Console.Write("Liczby doskonałe < 10 000 (wersja podstawowa): ");
            for (int n = 2; n < Limit; n++)
            {
                int sumaDzielnikow = 0;
                for (int d = 1; d <= n / 2; d++)
                {
                    iteracjePodstawowe++;
                    if (n % d == 0)
                    {
                        sumaDzielnikow += d;
                    }
                }

                if (sumaDzielnikow == n)
                {
                    Console.Write($"{n} ");
                }
            }
            Console.WriteLine();
            Console.WriteLine($"Liczba iteracji pętli wewnętrznej (do n/2): {iteracjePodstawowe:N0}");

            // --- Część 1B: Wersja zoptymalizowana (sprawdzanie dzielników do √n) ---
            long iteracjeZoptymalizowane = 0;
            Console.Write("Liczby doskonałe < 10 000 (wersja do √n):     ");
            for (int n = 2; n < Limit; n++)
            {
                int sumaDzielnikow = 1; // 1 jest dzielnikiem właściwym każdej liczby n >= 2
                for (int d = 2; d * d <= n; d++)
                {
                    iteracjeZoptymalizowane++;
                    if (n % d == 0)
                    {
                        sumaDzielnikow += d;
                        int drugiDzielnik = n / d;
                        if (drugiDzielnik != d)
                        {
                            sumaDzielnikow += drugiDzielnik;
                        }
                    }
                }

                if (sumaDzielnikow == n)
                {
                    Console.Write($"{n} ");
                }
            }
            Console.WriteLine();
            Console.WriteLine($"Liczba iteracji pętli wewnętrznej (do √n):  {iteracjeZoptymalizowane:N0}");
            Console.WriteLine($"Redukcja liczby iteracji: ok. {(double)iteracjePodstawowe / iteracjeZoptymalizowane:F1}x mniej.");

            // --- Część 2: Algorytm Euklidesa (NWD w pętli while) ---
            Console.WriteLine();
            Console.WriteLine("=== Największy wspólny dzielnik (algorytm Euklidesa) ===");

            int a = WczytajNaturalna("Podaj pierwszą liczbę naturalną (>= 1): ");
            if (a <= 0) return;

            int b = WczytajNaturalna("Podaj drugą liczbę naturalną (>= 1): ");
            if (b <= 0) return;

            int orgA = a, orgB = b;
            while (b != 0)
            {
                int reszta = a % b;
                a = b;
                b = reszta;
            }

            Console.WriteLine($"NWD({orgA}, {orgB}) = {a}");
        }

        private static int WczytajNaturalna(string komunikat)
        {
            while (true)
            {
                Console.Write(komunikat);
                string? wejscie = Console.ReadLine();
                if (wejscie is null) return 0;
                if (int.TryParse(wejscie, out int wartosc) && wartosc >= 1) return wartosc;
                Console.WriteLine("Błąd! Podaj liczbę całkowitą >= 1.");
            }
        }
    }
}
