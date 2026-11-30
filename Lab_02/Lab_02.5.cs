/*
 * Polecenie 5. Sito Eratostenesa
 *
 * Wyznacz wszystkie liczby pierwsze mniejsze od N = 1 000 000 metodą sita Eratostenesa:
 * utwórz tablicę bool[] zlozona = new bool[N], a następnie dla kolejnych liczb pierwszych p
 * (od 2 do √N) oznacz jako złożone wszystkie wielokrotności p, zaczynając od p².
 * Wyświetl liczbę znalezionych liczb pierwszych (powinno być 78 498) i 10 największych.
 * Zmierz czas działania i porównaj z metodą z instrukcji 4 (sprawdzanie dzielników każdej liczby).
 */

using System;
using System.Diagnostics;
using System.Text;

namespace Lab02
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            const int N = 1_000_000;

            // --- Metoda 1: Sito Eratostenesa ---
            Stopwatch swSito = Stopwatch.StartNew();

            bool[] zlozona = new bool[N];
            if (N > 0) zlozona[0] = true;
            if (N > 1) zlozona[1] = true;

            int granica = (int)Math.Sqrt(N);
            for (int p = 2; p <= granica; p++)
            {
                if (!zlozona[p])
                {
                    for (int wielokrotnosc = p * p; wielokrotnosc < N; wielokrotnosc += p)
                    {
                        zlozona[wielokrotnosc] = true;
                    }
                }
            }

            int liczbaPierwszychSito = 0;
            for (int i = 2; i < N; i++)
            {
                if (!zlozona[i])
                {
                    liczbaPierwszychSito++;
                }
            }

            swSito.Stop();

            // Zebranie 10 największych liczb pierwszych mniejszych od N
            int[] dziesiecNajwiekszych = new int[10];
            int indeks = 9;
            for (int i = N - 1; i >= 2 && indeks >= 0; i--)
            {
                if (!zlozona[i])
                {
                    dziesiecNajwiekszych[indeks] = i;
                    indeks--;
                }
            }

            Console.WriteLine($"Sito Eratostenesa (N = {N:N0}):");
            Console.WriteLine($"- Liczba znalezionych liczb pierwszych: {liczbaPierwszychSito}");
            Console.WriteLine($"- 10 największych: {string.Join(", ", dziesiecNajwiekszych)}");
            Console.WriteLine($"- Czas działania sita: {swSito.Elapsed.TotalMilliseconds:F2} ms");

            // --- Metoda 2: Naiwne sprawdzanie dzielników każdej liczby do √n ---
            Stopwatch swDzielniki = Stopwatch.StartNew();

            int liczbaPierwszychDzielniki = 0;
            for (int n = 2; n < N; n++)
            {
                if (CzyPierwsza(n))
                {
                    liczbaPierwszychDzielniki++;
                }
            }

            swDzielniki.Stop();

            Console.WriteLine();
            Console.WriteLine("Metoda sprawdzania dzielników każdej liczby do √n:");
            Console.WriteLine($"- Liczba znalezionych liczb pierwszych: {liczbaPierwszychDzielniki}");
            Console.WriteLine($"- Czas działania: {swDzielniki.Elapsed.TotalMilliseconds:F2} ms");

            if (swSito.Elapsed.TotalMilliseconds > 0)
            {
                Console.WriteLine($"Sito Eratostenesa było ok. {swDzielniki.Elapsed.TotalMilliseconds / swSito.Elapsed.TotalMilliseconds:F1}x szybsze.");
            }
        }

        private static bool CzyPierwsza(int n)
        {
            if (n < 2) return false;
            if (n == 2) return true;
            if (n % 2 == 0) return false;

            for (int d = 3; d * d <= n; d += 2)
            {
                if (n % d == 0) return false;
            }
            return true;
        }
    }
}
