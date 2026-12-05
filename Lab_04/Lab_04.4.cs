/*
 * Polecenie 4. Eksport pomiarów do CSV
 *
 * Wróć do polecenia 16 z ćwiczenia 2 (porównanie algorytmów sortowania) i dopisz zapis wyników
 * do pliku pomiary.csv w kulturze niezmiennej. Otwórz plik w programie Excel (Dane -> Z tekstu/CSV)
 * i utworz wykres. Dodaj też odczyt pliku z wcześniejszymi pomiarami i porównanie czasów
 * między uruchomieniami (Debug/Release).
 */

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;

namespace Lab04
{
    class Program
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

#if DEBUG
            const string Konfiguracja = "Debug";
#else
            const string Konfiguracja = "Release";
#endif

            string sciezkaCsv = Path.Combine(AppContext.BaseDirectory, "pomiary.csv");
            int[] rozmiary = { 1_000, 5_000, 10_000, 20_000 };

            // 1. Odczyt wcześniejszych pomiarów z pliku CSV (jeśli istnieje)
            var poprzednie = WczytajPomiary(sciezkaCsv);
            string? ostatniaSeria = null;
            if (poprzednie.Count > 0)
            {
                ostatniaSeria = poprzednie[^1].Data + " (" + poprzednie[^1].Konfiguracja + ")";
                Console.WriteLine($"Wczytano wcześniejszych rekordów z pomiary.csv: {poprzednie.Count}");
            }
            else
            {
                Console.WriteLine("Brak wcześniejszych pomiarów – zostanie utworzony nowy plik pomiary.csv.");
            }

            // 2. Pomiary w bieżącym uruchomieniu
            string znacznikCzasu = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", Inv);
            var biezace = new List<(string Data, string Konfiguracja, int N, double Bab, double Wst, double Wyb, double Arr)>();

            Console.WriteLine();
            Console.WriteLine($"=== Bieżące pomiary ({Konfiguracja}, {znacznikCzasu}) ===");
            Console.WriteLine($"{"n",8} | {"Bąbelkowe [ms]",15} | {"Wstawianie [ms]",15} | {"Wybór [ms]",12} | {"Array.Sort [ms]",15}");
            Console.WriteLine(new string('-', 76));

            foreach (int n in rozmiary)
            {
                int[] baza = GenerujLosowe(n);

                double tBab = ZmierzCzas((int[])baza.Clone(), SortujBabelkowo);
                double tWst = ZmierzCzas((int[])baza.Clone(), SortujPrzezWstawianie);
                double tWyb = ZmierzCzas((int[])baza.Clone(), SortujPrzezWybor);
                double tArr = ZmierzCzas((int[])baza.Clone(), Array.Sort);

                biezace.Add((znacznikCzasu, Konfiguracja, n, tBab, tWst, tWyb, tArr));
                Console.WriteLine($"{n,8} | {tBab,15:F3} | {tWst,15:F3} | {tWyb,12:F3} | {tArr,15:F3}");
            }

            // 3. Porównanie z ostatnim poprzednim uruchomieniem (dla każdego rozmiaru n)
            if (poprzednie.Count > 0 && ostatniaSeria != null)
            {
                Console.WriteLine();
                Console.WriteLine($"=== Porównanie z poprzednim uruchomieniem: {ostatniaSeria} ===");
                Console.WriteLine($"{"n",8} | {"Poprz. Bąb [ms]",15} | {"Teraz Bąb [ms]",15} | {"Poprz. Arr [ms]",15} | {"Teraz Arr [ms]",15}");
                Console.WriteLine(new string('-', 79));

                foreach (var cur in biezace)
                {
                    int idx = poprzednie.FindLastIndex(p => p.N == cur.N);
                    if (idx >= 0)
                    {
                        var prev = poprzednie[idx];
                        Console.WriteLine($"{cur.N,8} | {prev.Bab,15:F3} | {cur.Bab,15:F3} | {prev.Arr,15:F3} | {cur.Arr,15:F3}");
                    }
                }
            }

            // 4. Dopisanie bieżących pomiarów do CSV w CultureInfo.InvariantCulture
            ZapiszPomiary(sciezkaCsv, biezace);
            Console.WriteLine();
            Console.WriteLine($"Zapisano wyniki w kulturze niezmiennej do: {sciezkaCsv}");
        }

        private static List<(string Data, string Konfiguracja, int N, double Bab, double Wst, double Wyb, double Arr)> WczytajPomiary(string sciezka)
        {
            var wynik = new List<(string, string, int, double, double, double, double)>();
            if (!File.Exists(sciezka))
            {
                return wynik;
            }

            try
            {
                foreach (string linia in File.ReadLines(sciezka, Encoding.UTF8))
                {
                    if (string.IsNullOrWhiteSpace(linia) || linia.StartsWith("data;", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    string[] p = linia.Split(';');
                    if (p.Length < 7) continue;

                    if (int.TryParse(p[2], NumberStyles.Integer, Inv, out int n) &&
                        double.TryParse(p[3], NumberStyles.Float, Inv, out double bab) &&
                        double.TryParse(p[4], NumberStyles.Float, Inv, out double wst) &&
                        double.TryParse(p[5], NumberStyles.Float, Inv, out double wyb) &&
                        double.TryParse(p[6], NumberStyles.Float, Inv, out double arr))
                    {
                        wynik.Add((p[0], p[1], n, bab, wst, wyb, arr));
                    }
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Ostrzeżenie: nie udało się odczytać pliku CSV ({ex.Message}).");
            }

            return wynik;
        }

        private static void ZapiszPomiary(
            string sciezka,
            List<(string Data, string Konfiguracja, int N, double Bab, double Wst, double Wyb, double Arr)> dane)
        {
            try
            {
                bool dodajNaglowek = !File.Exists(sciezka) || new FileInfo(sciezka).Length == 0;
                using (var sw = new StreamWriter(sciezka, true, Encoding.UTF8))
                {
                    if (dodajNaglowek)
                    {
                        sw.WriteLine("data;konfiguracja;n;babelkowe_ms;wstawianie_ms;wybor_ms;arraysort_ms");
                    }

                    foreach (var r in dane)
                    {
                        sw.WriteLine(string.Join(";",
                            r.Data,
                            r.Konfiguracja,
                            r.N.ToString(Inv),
                            r.Bab.ToString("F4", Inv),
                            r.Wst.ToString("F4", Inv),
                            r.Wyb.ToString("F4", Inv),
                            r.Arr.ToString("F4", Inv)));
                    }
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Błąd zapisu do pliku CSV: {ex.Message}");
            }
        }

        private static double ZmierzCzas(int[] dane, Action<int[]> metoda)
        {
            Stopwatch sw = Stopwatch.StartNew();
            metoda(dane);
            sw.Stop();
            if (!CzyPosortowana(dane))
            {
                throw new InvalidOperationException("Błąd sortowania!");
            }
            return sw.Elapsed.TotalMilliseconds;
        }

        private static int[] GenerujLosowe(int n)
        {
            Random los = new Random(12345);
            int[] t = new int[n];
            for (int i = 0; i < n; i++) t[i] = los.Next();
            return t;
        }

        private static bool CzyPosortowana(int[] t)
        {
            for (int i = 1; i < t.Length; i++)
            {
                if (t[i - 1] > t[i]) return false;
            }
            return true;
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
