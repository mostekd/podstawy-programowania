/*
 * Polecenie 16. Trzy sortowania – porównanie
 *
 * Zaimplementuj trzy algorytmy sortowania z listingów 2.14–2.16. Dla tablic o rozmiarach
 * 1 000, 5 000, 10 000 i 20 000 elementów zmierz czas każdego algorytmu (na kopiach tych samych danych)
 * oraz Array.Sort. Wyniki przedstaw w tabeli, a następnie powtórz pomiar dla danych już posortowanych
 * i posortowanych odwrotnie. Który algorytm najbardziej „korzysta” z wstępnego uporządkowania danych?
 * Przed pomiarem sprawdź poprawność sortowania metodą CzyPosortowana(int[] t), którą napiszesz samodzielnie.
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

            // Weryfikacja poprawności algorytmów przed pomiarem czasu
            if (!ZweryfikujAlgorytmy())
            {
                Console.WriteLine("Błąd: co najmniej jeden algorytm sortuje niepoprawnie!");
                return;
            }
            Console.WriteLine("Weryfikacja metodą CzyPosortowana zakończona sukcesem.");
            Console.WriteLine();

            int[] rozmiary = { 1_000, 5_000, 10_000, 20_000 };

            PrzeprowadzSeriePomiarow("Dane losowe", rozmiary, GenerujLosowe);
            PrzeprowadzSeriePomiarow("Dane już posortowane (rosnąco)", rozmiary, GenerujPosortowane);
            PrzeprowadzSeriePomiarow("Dane posortowane odwrotnie (malejąco)", rozmiary, GenerujOdwrotne);

            Console.WriteLine("Wniosek:");
            Console.WriteLine("- Dla danych już posortowanych (lub prawie posortowanych) zarówno sortowanie bąbelkowe");
            Console.WriteLine("  z flagą, jak i sortowanie przez wstawianie osiągają złożoność O(n), ale sortowanie");
            Console.WriteLine("  przez wstawianie wykonuje najmniej operacji (tylko n - 1 porównań bez żadnych zamian)");
            Console.WriteLine("  i najlepiej wykorzystuje częściowe uporządkowanie danych.");
            Console.WriteLine("- Sortowanie przez wybór zawsze wykonuje ok. n²/2 porównań niezależnie od danych.");
        }

        private static bool ZweryfikujAlgorytmy()
        {
            int[] wzorzec = { 42, -5, 17, 0, 42, 9, -100, 15, 3, 8 };

            int[] t1 = (int[])wzorzec.Clone();
            SortujBabelkowo(t1);

            int[] t2 = (int[])wzorzec.Clone();
            SortujPrzezWstawianie(t2);

            int[] t3 = (int[])wzorzec.Clone();
            SortujPrzezWybor(t3);

            return CzyPosortowana(t1) && CzyPosortowana(t2) && CzyPosortowana(t3);
        }

        private static void PrzeprowadzSeriePomiarow(string tytul, int[] rozmiary, Func<int, int[]> generator)
        {
            Console.WriteLine($"=== {tytul} ===");
            Console.WriteLine($"{"n",8} | {"Bąbelkowe [ms]",15} | {"Wstawianie [ms]",15} | {"Wybór [ms]",12} | {"Array.Sort [ms]",15}");
            Console.WriteLine(new string('-', 76));

            foreach (int n in rozmiary)
            {
                int[] baza = generator(n);

                double tBab = ZmierzCzasSortowania((int[])baza.Clone(), SortujBabelkowo);
                double tWst = ZmierzCzasSortowania((int[])baza.Clone(), SortujPrzezWstawianie);
                double tWyb = ZmierzCzasSortowania((int[])baza.Clone(), SortujPrzezWybor);
                double tArr = ZmierzCzasSortowania((int[])baza.Clone(), Array.Sort);

                Console.WriteLine($"{n,8} | {tBab,15:F2} | {tWst,15:F2} | {tWyb,12:F2} | {tArr,15:F3}");
            }
            Console.WriteLine();
        }

        private static double ZmierzCzasSortowania(int[] dane, Action<int[]> metodaSortujaca)
        {
            Stopwatch sw = Stopwatch.StartNew();
            metodaSortujaca(dane);
            sw.Stop();

            if (!CzyPosortowana(dane))
            {
                throw new InvalidOperationException("Tablica nie została poprawnie posortowana!");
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

        private static int[] GenerujPosortowane(int n)
        {
            int[] t = new int[n];
            for (int i = 0; i < n; i++) t[i] = i;
            return t;
        }

        private static int[] GenerujOdwrotne(int n)
        {
            int[] t = new int[n];
            for (int i = 0; i < n; i++) t[i] = n - i;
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
