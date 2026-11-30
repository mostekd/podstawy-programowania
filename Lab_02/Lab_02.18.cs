/*
 * Polecenie 18. Sortowanie zliczające – algorytm liniowy
 *
 * Dla 10 000 000 ocen z przedziału 0–100 zaimplementuj sortowanie przez zliczanie (counting sort):
 * zlicz wystąpienia każdej wartości w tablicy int[101], a następnie odtwórz posortowaną tablicę.
 * Porównaj czas z Array.Sort. Dlaczego ten algorytm ma złożoność O(n + k) i kiedy nie można go zastosować?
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

            const int N = 10_000_000;
            const int ZakresK = 101; // wartości 0..100

            int[] daneCounting = new int[N];
            Random los = new Random(42);
            for (int i = 0; i < N; i++)
            {
                daneCounting[i] = los.Next(0, ZakresK);
            }

            int[] daneArraySort = (int[])daneCounting.Clone();

            // 1. Counting sort
            Stopwatch swCounting = Stopwatch.StartNew();

            int[] liczniki = new int[ZakresK];
            for (int i = 0; i < daneCounting.Length; i++)
            {
                liczniki[daneCounting[i]]++;
            }

            int pozycja = 0;
            for (int wartosc = 0; wartosc < ZakresK; wartosc++)
            {
                int ile = liczniki[wartosc];
                for (int c = 0; c < ile; c++)
                {
                    daneCounting[pozycja++] = wartosc;
                }
            }

            swCounting.Stop();

            // 2. Array.Sort
            Stopwatch swArraySort = Stopwatch.StartNew();
            Array.Sort(daneArraySort);
            swArraySort.Stop();

            // Weryfikacja zgodności wyników
            bool zgodne = daneCounting.AsSpan().SequenceEqual(daneArraySort);

            Console.WriteLine($"Sortowanie {N:N0} liczb całkowitych z przedziału 0..100:");
            Console.WriteLine($"- Counting Sort: {swCounting.Elapsed.TotalMilliseconds,8:F2} ms");
            Console.WriteLine($"- Array.Sort:    {swArraySort.Elapsed.TotalMilliseconds,8:F2} ms");
            Console.WriteLine($"- Zgodność wyników: {zgodne}");
            if (swCounting.Elapsed.TotalMilliseconds > 0)
            {
                Console.WriteLine($"- Przyspieszenie: ok. {swArraySort.Elapsed.TotalMilliseconds / swCounting.Elapsed.TotalMilliseconds:F1}x");
            }

            Console.WriteLine();
            Console.WriteLine("Analiza algorytmu:");
            Console.WriteLine("- Złożoność O(n + k): zliczenie elementów wymaga n kroków, a przejście po tablicy");
            Console.WriteLine("  liczników i zapis wyniku wymaga k + n kroków (brak porównań między elementami).");
            Console.WriteLine("- Kiedy NIE można go zastosować: gdy klucze nie są małymi liczbami całkowitymi");
            Console.WriteLine("  (np. liczby zmiennoprzecinkowe double, dowolne napisy) lub gdy rozpiętość k");
            Console.WriteLine("  jest bardzo duża (np. pełny zakres int – tablica liczników nie zmieści się w RAM).");
        }
    }
}
