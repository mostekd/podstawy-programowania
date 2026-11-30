/*
 * Polecenie 19. Wykres złożoności
 *
 * Rozszerz polecenie 16 tak, aby wyniki pomiarów zapisywały się w formacie CSV
 * (n;czas_babelkowe;czas_wstawianie;…) – na razie wypisz je na ekran i skopiuj do arkusza.
 * W programie Excel sporządź wykres z osiami w skali logarytmicznej i naniesionymi liniami
 * k·n² oraz k·n·log n (jak w instrukcji 4). Na podstawie nachylenia linii oceń złożoność każdego algorytmu.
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

            int[] rozmiary = { 1_000, 2_000, 4_000, 8_000, 12_000, 16_000, 20_000 };

            // Wyznaczenie współczynników skalujących k do linii teoretycznych na bazie rozmiaru 10 000 (lub 8 000)
            Console.WriteLine("=== DANE CSV DO SKOPIOWANIA DO PROGRAMU EXCEL ===");
            Console.WriteLine("n;czas_babelkowe_ms;czas_wstawianie_ms;czas_wybor_ms;czas_arraysort_ms;teoria_n2_ref;teoria_nlogn_ref");

            // Stałe kalibracyjne (orientacyjne dla porównania nachylenia na wykresie log-log)
            const double K2 = 1e-6;
            const double KLog = 5e-5;

            foreach (int n in rozmiary)
            {
                int[] baza = GenerujLosowe(n);

                double tBab = Zmierz((int[])baza.Clone(), SortujBabelkowo);
                double tWst = Zmierz((int[])baza.Clone(), SortujPrzezWstawianie);
                double tWyb = Zmierz((int[])baza.Clone(), SortujPrzezWybor);
                double tArr = Zmierz((int[])baza.Clone(), Array.Sort);

                double teoriaN2 = K2 * n * n;
                double teoriaNLogN = KLog * n * Math.Log2(n);

                Console.WriteLine($"{n};{tBab:F4};{tWst:F4};{tWyb:F4};{tArr:F4};{teoriaN2:F4};{teoriaNLogN:F4}");
            }

            Console.WriteLine();
            Console.WriteLine("Instrukcja wykonania wykresu w programie Excel:");
            Console.WriteLine("1. Skopiuj powyższe wiersze CSV (od nagłówka n;...) i wklej do arkusza (Dane -> Tekst jako kolumny, separator ';').");
            Console.WriteLine("2. Wstaw wykres punktowy z prostymi liniami dla wszystkich serii względem kolumny n.");
            Console.WriteLine("3. Sformatuj oś X oraz oś Y jako skale logarytmiczne (podstawa 10).");
            Console.WriteLine("4. Porównaj nachylenie krzywych: algorytmy O(n²) są równoległe do linii teoria_n2_ref (nachylenie ~2),");
            Console.WriteLine("   natomiast Array.Sort ma nachylenie bliskie 1 (jak linia teoria_nlogn_ref).");
        }

        private static double Zmierz(int[] dane, Action<int[]> sortuj)
        {
            Stopwatch sw = Stopwatch.StartNew();
            sortuj(dane);
            sw.Stop();
            return sw.Elapsed.TotalMilliseconds;
        }

        private static int[] GenerujLosowe(int n)
        {
            Random los = new Random(12345);
            int[] t = new int[n];
            for (int i = 0; i < n; i++) t[i] = los.Next();
            return t;
        }

        private static void SortujBabelkowo(int[] t)
        {
            for (int przebieg = 0; przebieg < t.Length - 1; przebieg++)
            {
                bool zamiana = false;
                for (int i = 0; i < t.Length - 1 - przebieg; i++)
                {
                    if (t[i] > t[i + 1])
                    {
                        (t[i], t[i + 1]) = (t[i + 1], t[i]);
                        zamiana = true;
                    }
                }
                if (!zamiana) break;
            }
        }

        private static void SortujPrzezWstawianie(int[] t)
        {
            for (int i = 1; i < t.Length; i++)
            {
                int klucz = t[i];
                int j = i - 1;
                while (j >= 0 && t[j] > klucz)
                {
                    t[j + 1] = t[j];
                    j--;
                }
                t[j + 1] = klucz;
            }
        }

        private static void SortujPrzezWybor(int[] t)
        {
            for (int i = 0; i < t.Length - 1; i++)
            {
                int iMin = i;
                for (int j = i + 1; j < t.Length; j++)
                {
                    if (t[j] < t[iMin]) iMin = j;
                }
                (t[i], t[iMin]) = (t[iMin], t[i]);
            }
        }
    }
}
