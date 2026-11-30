/*
 * Polecenie 15. Wartości funkcji trzema pętlami
 *
 * Wyświetl w formie tabeli (kolumny x i y) wartości funkcji y = x² − 4x + 3 dla x od −2 do 6 z krokiem 0,5.
 * Wykonaj zadanie trzykrotnie: pętlą for, while i do…while. Która pętla jest najbardziej naturalna w tym zadaniu?
 * Zwróć uwagę na problem kumulacji błędu przy sumowaniu kroku 0,5 – zaproponuj wersję,
 * w której zmienną sterującą jest licznik całkowity.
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

            // 1. Wersja z pętlą for (zmienna sterująca double)
            Console.WriteLine("=== 1. Pętla for ===");
            Console.WriteLine($"{"x",8} | {"y",10}");
            Console.WriteLine(new string('-', 21));
            for (double x = -2.0; x <= 6.0; x += 0.5)
            {
                double y = x * x - 4.0 * x + 3.0;
                Console.WriteLine($"{x,8:F1} | {y,10:F2}");
            }

            // 2. Wersja z pętlą while
            Console.WriteLine();
            Console.WriteLine("=== 2. Pętla while ===");
            Console.WriteLine($"{"x",8} | {"y",10}");
            Console.WriteLine(new string('-', 21));
            double xWhile = -2.0;
            while (xWhile <= 6.0)
            {
                double y = xWhile * xWhile - 4.0 * xWhile + 3.0;
                Console.WriteLine($"{xWhile,8:F1} | {y,10:F2}");
                xWhile += 0.5;
            }

            // 3. Wersja z pętlą do...while
            Console.WriteLine();
            Console.WriteLine("=== 3. Pętla do...while ===");
            Console.WriteLine($"{"x",8} | {"y",10}");
            Console.WriteLine(new string('-', 21));
            double xDoWhile = -2.0;
            do
            {
                double y = xDoWhile * xDoWhile - 4.0 * xDoWhile + 3.0;
                Console.WriteLine($"{xDoWhile,8:F1} | {y,10:F2}");
                xDoWhile += 0.5;
            } while (xDoWhile <= 6.0);

            // 4. Wersja zalecana: pętla for z licznikiem całkowitym (brak kumulacji błędu dla dowolnego kroku)
            Console.WriteLine();
            Console.WriteLine("=== 4. Pętla for z licznikiem całkowitym (zalecana) ===");
            Console.WriteLine($"{"x",8} | {"y",10}");
            Console.WriteLine(new string('-', 21));
            const double Poczatek = -2.0;
            const double Krok = 0.5;
            const int LiczbaKrokow = 16; // (6.0 - (-2.0)) / 0.5 = 16

            for (int i = 0; i <= LiczbaKrokow; i++)
            {
                double x = Poczatek + i * Krok;
                double y = x * x - 4.0 * x + 3.0;
                Console.WriteLine($"{x,8:F1} | {y,10:F2}");
            }

            Console.WriteLine();
            Console.WriteLine("Wnioski:");
            Console.WriteLine("- Najbardziej naturalna jest pętla for, ponieważ liczba powtórzeń (kroków) jest znana z góry.");
            Console.WriteLine("- Sterowanie pętlą za pomocą licznika całkowitego eliminuje ryzyko pominięcia ostatniej");
            Console.WriteLine("  iteracji (np. przy kroku 0,1, który nie ma dokładnej reprezentacji binarnej w double).");
        }
    }
}
