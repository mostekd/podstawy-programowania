/*
 * Polecenie 11. Zestaw funkcji rekurencyjnych
 *
 * Napisz rekurencyjnie (bez pętli!) metody:
 * (a) int Suma(int[] t, int i) – suma elementów tablicy od indeksu i do końca,
 * (b) bool CzyPalindrom(string s) – porównanie pierwszego i ostatniego znaku i rekurencja dla środka,
 * (c) int Max(int[] t, int n) – maksimum z pierwszych n elementów,
 * (d) string Odwroc(string s),
 * (e) int SzukajBinarnieRek(int[] t, int x, int lewy, int prawy).
 */

using System;
using System.Text;

namespace Lab03
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            int[] dane = { 4, 15, -3, 27, 8, 12 };

            // (a) Suma od indeksu i
            Console.WriteLine($"Tablica: [{string.Join(", ", dane)}]");
            Console.WriteLine($"(a) Suma od indeksu 0: {Suma(dane, 0)}");
            Console.WriteLine($"(a) Suma od indeksu 3: {Suma(dane, 3)}");

            // (b) Palindrom
            Console.WriteLine();
            Console.WriteLine($"(b) CzyPalindrom(\"kajak\") = {CzyPalindrom("kajak")}");
            Console.WriteLine($"(b) CzyPalindrom(\"abba\")  = {CzyPalindrom("abba")}");
            Console.WriteLine($"(b) CzyPalindrom(\"domek\") = {CzyPalindrom("domek")}");
            Console.WriteLine($"(b) CzyPalindrom(\"\")      = {CzyPalindrom("")}");

            // (c) Maksimum z pierwszych n elementów
            Console.WriteLine();
            Console.WriteLine($"(c) Max z pierwszych 3 elementów: {Max(dane, 3)}");
            Console.WriteLine($"(c) Max z całej tablicy (n=6):    {Max(dane, dane.Length)}");

            // (d) Odwracanie napisu
            Console.WriteLine();
            Console.WriteLine($"(d) Odwroc(\"Programowanie\") = \"{Odwroc("Programowanie")}\"");
            Console.WriteLine($"(d) Odwroc(\"C#\")            = \"{Odwroc("C#")}\"");

            // (e) Rekurencyjne wyszukiwanie binarne
            int[] posortowana = { 2, 5, 8, 12, 16, 23, 38, 56, 72, 91 };
            Console.WriteLine();
            Console.WriteLine($"Tablica posortowana: [{string.Join(", ", posortowana)}]");
            Console.WriteLine($"(e) SzukajBinarnieRek(23) -> indeks: {SzukajBinarnieRek(posortowana, 23, 0, posortowana.Length - 1)}");
            Console.WriteLine($"(e) SzukajBinarnieRek(91) -> indeks: {SzukajBinarnieRek(posortowana, 91, 0, posortowana.Length - 1)}");
            Console.WriteLine($"(e) SzukajBinarnieRek(15) -> indeks: {SzukajBinarnieRek(posortowana, 15, 0, posortowana.Length - 1)}");
        }

        // (a) Rekurencyjna suma elementów tablicy od indeksu i do końca
        static int Suma(int[] t, int i)
        {
            if (i < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(i), "Indeks nie może być ujemny.");
            }
            if (i >= t.Length)
            {
                return 0;
            }
            return t[i] + Suma(t, i + 1);
        }

        // (b) Rekurencyjne sprawdzenie palindromu
        static bool CzyPalindrom(string s)
        {
            if (s.Length <= 1)
            {
                return true;
            }
            if (s[0] != s[s.Length - 1])
            {
                return false;
            }
            return CzyPalindrom(s.Substring(1, s.Length - 2));
        }

        // (c) Rekurencyjne maksimum z pierwszych n elementów tablicy
        static int Max(int[] t, int n)
        {
            if (n <= 0 || n > t.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(n), "Parametr n musi mieścić się w zakresie 1..t.Length.");
            }
            if (n == 1)
            {
                return t[0];
            }
            int maxPoprzednich = Max(t, n - 1);
            return t[n - 1] > maxPoprzednich ? t[n - 1] : maxPoprzednich;
        }

        // (d) Rekurencyjne odwrócenie łańcucha znaków
        static string Odwroc(string s)
        {
            if (s.Length <= 1)
            {
                return s;
            }
            return s[s.Length - 1] + Odwroc(s.Substring(0, s.Length - 1));
        }

        // (e) Rekurencyjne wyszukiwanie binarne
        static int SzukajBinarnieRek(int[] t, int x, int lewy, int prawy)
        {
            if (lewy > prawy)
            {
                return -1;
            }

            int srodek = lewy + (prawy - lewy) / 2;
            if (t[srodek] == x)
            {
                return srodek;
            }

            if (t[srodek] < x)
            {
                return SzukajBinarnieRek(t, x, srodek + 1, prawy);
            }

            return SzukajBinarnieRek(t, x, lewy, srodek - 1);
        }
    }
}
