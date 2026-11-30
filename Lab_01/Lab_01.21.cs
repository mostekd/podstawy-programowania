/*
 * Polecenie 21. Ciąg Collatza
 *
 * Dla liczby n ciąg Collatza powstaje według reguły: jeśli n jest parzyste, następny wyraz to n/2,
 * w przeciwnym razie 3n + 1; ciąg kończy się po osiągnięciu 1.
 * Znajdź liczbę z przedziału 1–1 000 000, dla której ciąg jest najdłuższy.
 * Użyj typu long dla wyrazów ciągu (dlaczego?) i zmierz czas obliczeń klasą System.Diagnostics.Stopwatch.
 */

using System;
using System.Diagnostics;
using System.Text;

namespace Lab01
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            /*
             * Dlaczego typ long?
             * Mimo że liczba początkowa n <= 1 000 000 mieści się w typie int, wyrazy pośrednie
             * ciągu Collatza podczas wielokrotnego mnożenia przez 3n + 1 mogą chwilowo przekroczyć
             * zakres Int32 (ok. 2,14 mld), co przy użyciu int wywołałoby ciche przepełnienie
             * i błędny wynik (a nawet pętlę nieskończoną).
             */

            const int GornyZakres = 1_000_000;

            Stopwatch stoper = Stopwatch.StartNew();

            int najlepszaLiczba = 1;
            int najwiekszaDlugosc = 1;

            for (int start = 1; start <= GornyZakres; start++)
            {
                long wyraz = start;
                int dlugosc = 1;

                while (wyraz != 1)
                {
                    if (wyraz % 2 == 0)
                    {
                        wyraz /= 2;
                    }
                    else
                    {
                        wyraz = 3 * wyraz + 1;
                    }
                    dlugosc++;
                }

                if (dlugosc > najwiekszaDlugosc)
                {
                    najwiekszaDlugosc = dlugosc;
                    najlepszaLiczba = start;
                }
            }

            stoper.Stop();

            Console.WriteLine($"Najdłuższy ciąg Collatza w przedziale 1–{GornyZakres:N0}:");
            Console.WriteLine($"Liczba początkowa: {najlepszaLiczba}");
            Console.WriteLine($"Liczba wyrazów:    {najwiekszaDlugosc} (liczba kroków: {najwiekszaDlugosc - 1})");
            Console.WriteLine($"Czas obliczeń:     {stoper.Elapsed.TotalMilliseconds:F2} ms");
        }
    }
}
