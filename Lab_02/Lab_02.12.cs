/*
 * Polecenie 12. Analiza częstości liter
 *
 * Wczytaj dowolny tekst i za pomocą Dictionary<char, int> policz wystąpienia każdej litery
 * (bez rozróżniania wielkości – char.ToLower, pomijając znaki niebędące literami – char.IsLetter).
 * Wyświetl 5 najczęstszych liter. Taka analiza częstości jest podstawą łamania prostych szyfrów
 * podstawieniowych.
 * Wskazówka: posortowanie słownika według wartości:
 * foreach (var p in licznik.OrderByDescending(p => p.Value).Take(5)).
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lab02
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Wpisz dowolny tekst do analizy częstości liter:");
            string? tekst = Console.ReadLine();

            if (string.IsNullOrEmpty(tekst))
            {
                Console.WriteLine("Nie podano żadnego tekstu.");
                return;
            }

            Dictionary<char, int> licznik = new Dictionary<char, int>();
            int sumaLiter = 0;

            foreach (char znak in tekst)
            {
                if (!char.IsLetter(znak))
                {
                    continue;
                }

                char malaLitera = char.ToLower(znak);
                if (licznik.ContainsKey(malaLitera))
                {
                    licznik[malaLitera]++;
                }
                else
                {
                    licznik[malaLitera] = 1;
                }
                sumaLiter++;
            }

            if (sumaLiter == 0)
            {
                Console.WriteLine("W podanym tekście nie znaleziono żadnych liter.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"Łączna liczba liter: {sumaLiter}, unikalnych liter: {licznik.Count}");
            Console.WriteLine("5 najczęstszych liter:");

            foreach (KeyValuePair<char, int> para in licznik
                .OrderByDescending(p => p.Value)
                .ThenBy(p => p.Key)
                .Take(5))
            {
                double udzialProcent = (double)para.Value / sumaLiter * 100.0;
                Console.WriteLine($"'{para.Key}' -> {para.Value,4} wystąpień ({udzialProcent:F1}%)");
            }
        }
    }
}
