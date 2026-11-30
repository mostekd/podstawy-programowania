/*
 * Polecenie 14. Wszystkie permutacje i problem hetmanów
 *
 * Napisz rekurencyjną metodę wypisującą wszystkie permutacje znaków słowa (np. „ABC” -> ABC, ACB,
 * BAC, BCA, CAB, CBA). Następnie, stosując rekurencję z nawrotami (backtracking), znajdź liczbę
 * rozstawień 8 hetmanów na szachownicy tak, aby się wzajemnie nie atakowały (poprawna odpowiedź: 92).
 */

using System;
using System.Text;

namespace Lab03
{
    class Program
    {
        private static int liczbaRozwiazanHetmanow = 0;
        private static int[]? pierwszeRozwiazanie = null;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Część 1: Wszystkie permutacje znaków słowa
            const string slowo = "ABC";
            Console.WriteLine($"Wszystkie permutacje znaków słowa \"{slowo}\":");
            WypiszPermutacje(slowo);

            // Część 2: Problem 8 hetmanów (backtracking)
            Console.WriteLine();
            const int RozmiarSzachownicy = 8;
            int[] kolumny = new int[RozmiarSzachownicy];
            liczbaRozwiazanHetmanow = 0;
            pierwszeRozwiazanie = null;

            RozwiazHetmanow(0, kolumny);

            Console.WriteLine($"Liczba bezpiecznych rozstawień {RozmiarSzachownicy} hetmanów: {liczbaRozwiazanHetmanow}");

            if (pierwszeRozwiazanie != null)
            {
                Console.WriteLine("Przykładowe pierwsze rozwiązanie:");
                DrukujSzachownice(pierwszeRozwiazanie);
            }
        }

        static void WypiszPermutacje(string slowo)
        {
            if (string.IsNullOrEmpty(slowo))
            {
                return;
            }

            char[] znaki = slowo.ToCharArray();
            GenerujPermutacje(znaki, 0);
        }

        static void GenerujPermutacje(char[] znaki, int start)
        {
            if (start == znaki.Length - 1)
            {
                Console.WriteLine($"  {new string(znaki)}");
                return;
            }

            for (int i = start; i < znaki.Length; i++)
            {
                (znaki[start], znaki[i]) = (znaki[i], znaki[start]);
                GenerujPermutacje(znaki, start + 1);
                (znaki[start], znaki[i]) = (znaki[i], znaki[start]); // powrót (backtrack)
            }
        }

        static void RozwiazHetmanow(int wiersz, int[] kolumny)
        {
            int n = kolumny.Length;
            if (wiersz == n)
            {
                liczbaRozwiazanHetmanow++;
                if (pierwszeRozwiazanie == null)
                {
                    pierwszeRozwiazanie = (int[])kolumny.Clone();
                }
                return;
            }

            for (int k = 0; k < n; k++)
            {
                if (CzyBezpiecznePole(wiersz, k, kolumny))
                {
                    kolumny[wiersz] = k;
                    RozwiazHetmanow(wiersz + 1, kolumny);
                }
            }
        }

        static bool CzyBezpiecznePole(int wiersz, int kolumna, int[] kolumny)
        {
            for (int w = 0; w < wiersz; w++)
            {
                int zajetaKolumna = kolumny[w];
                // Ta sama kolumna lub ta sama przekątna
                if (zajetaKolumna == kolumna || Math.Abs(wiersz - w) == Math.Abs(kolumna - zajetaKolumna))
                {
                    return false;
                }
            }
            return true;
        }

        static void DrukujSzachownice(int[] kolumny)
        {
            int n = kolumny.Length;
            for (int w = 0; w < n; w++)
            {
                Console.Write("  ");
                for (int k = 0; k < n; k++)
                {
                    Console.Write(kolumny[w] == k ? "H " : ". ");
                }
                Console.WriteLine();
            }
        }
    }
}
