/*
 * Polecenie 6. Macierz i jej analiza
 *
 * Utwórz tablicę 10 × 10 wypełnioną losowymi liczbami 0–999 i wyświetl ją w czytelnej formie
 * (wyrównanie kolumn). Następnie wyznacz i wyświetl:
 * - sumę wszystkich elementów oraz sumę elementów na przekątnej głównej i przekątnej pobocznej,
 * - wartość maksymalną wraz z jej współrzędnymi (wiersz, kolumna),
 * - numer wiersza o największej sumie elementów.
 * Przy wydruku wyróżnij kolorem element maksymalny (Console.ForegroundColor).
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

            const int Rozmiar = 10;
            int[,] macierz = new int[Rozmiar, Rozmiar];

            int sumaWszystkich = 0;
            int sumaGlowna = 0;
            int sumaPoboczna = 0;
            int maxWartosc = int.MinValue;
            int maxWiersz = 0;
            int maxKolumna = 0;
            int wierszMaxSumy = 0;
            int maxSumaWiersza = int.MinValue;

            // Wypełnienie macierzy i jednoczesna analiza statystyk
            for (int w = 0; w < Rozmiar; w++)
            {
                int sumaWiersza = 0;
                for (int k = 0; k < Rozmiar; k++)
                {
                    int val = Random.Shared.Next(0, 1000);
                    macierz[w, k] = val;

                    sumaWszystkich += val;
                    sumaWiersza += val;

                    if (w == k) sumaGlowna += val;
                    if (w + k == Rozmiar - 1) sumaPoboczna += val;

                    if (val > maxWartosc)
                    {
                        maxWartosc = val;
                        maxWiersz = w;
                        maxKolumna = k;
                    }
                }

                if (sumaWiersza > maxSumaWiersza)
                {
                    maxSumaWiersza = sumaWiersza;
                    wierszMaxSumy = w;
                }
            }

            // Wydruk macierzy z wyróżnieniem elementu maksymalnego
            Console.WriteLine("Macierz 10 x 10 (element maksymalny wyróżniony kolorem żółtym):");
            Console.Write("     ");
            for (int k = 0; k < Rozmiar; k++)
            {
                Console.Write($"{k,5}");
            }
            Console.WriteLine();
            Console.WriteLine("     " + new string('-', Rozmiar * 5));

            for (int w = 0; w < Rozmiar; w++)
            {
                Console.Write($"{w,3}: ");
                for (int k = 0; k < Rozmiar; k++)
                {
                    if (w == maxWiersz && k == maxKolumna)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write($"{macierz[w, k],5}");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.Write($"{macierz[w, k],5}");
                    }
                }
                Console.WriteLine();
            }

            Console.WriteLine();
            Console.WriteLine($"Suma wszystkich elementów:         {sumaWszystkich}");
            Console.WriteLine($"Suma na przekątnej głównej:        {sumaGlowna}");
            Console.WriteLine($"Suma na przekątnej pobocznej:      {sumaPoboczna}");
            Console.WriteLine($"Wartość maksymalna:                {maxWartosc} (wiersz: {maxWiersz}, kolumna: {maxKolumna})");
            Console.WriteLine($"Wiersz o największej sumie (0..9): {wierszMaxSumy} (suma = {maxSumaWiersza})");
        }
    }
}
