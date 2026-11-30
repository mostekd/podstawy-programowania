/*
 * Polecenie 9. Metody operujące na tablicach
 *
 * Przenieś algorytmy z ćwiczenia 2 do zestawu metod:
 * int[] Losuj(int n, int min, int max),
 * void Drukuj(int[] t, int naWiersz = 10),
 * bool CzyPosortowana(int[] t),
 * void Sortuj(int[] t) (dowolny algorytm),
 * int SzukajBinarnie(int[] t, int x).
 * Main ma tylko wywoływać kolejne metody.
 * Dodaj przeciążoną wersję Drukuj(int[,] m) dla tablic dwuwymiarowych.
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

            int[] tablica = Losuj(25, 1, 100);
            Console.WriteLine("Tablica wylosowana:");
            Drukuj(tablica);
            Console.WriteLine($"Czy posortowana? {CzyPosortowana(tablica)}");

            Sortuj(tablica);
            Console.WriteLine("\nTablica po sortowaniu:");
            Drukuj(tablica, naWiersz: 10);
            Console.WriteLine($"Czy posortowana? {CzyPosortowana(tablica)}");

            int szukana = tablica[tablica.Length / 2];
            int indeks = SzukajBinarnie(tablica, szukana);
            Console.WriteLine($"\nWyszukiwanie binarne liczby {szukana}: indeks = {indeks}");
            Console.WriteLine($"Wyszukiwanie binarne liczby -5: indeks = {SzukajBinarnie(tablica, -5)}");

            int[,] macierz =
            {
                { 1, 12, 123 },
                { 45, 6, 78 }
            };
            Console.WriteLine("\nPrzeciążona metoda Drukuj(int[,] m) dla tablicy 2D:");
            Drukuj(macierz);
        }

        static int[] Losuj(int n, int min, int max)
        {
            if (n < 0) throw new ArgumentOutOfRangeException(nameof(n), "Rozmiar tablicy nie może być ujemny.");
            if (min > max) throw new ArgumentException("Wartość min nie może być większa od max.");

            int[] wynik = new int[n];
            for (int i = 0; i < n; i++)
            {
                wynik[i] = Random.Shared.Next(min, max + 1);
            }
            return wynik;
        }

        static void Drukuj(int[] t, int naWiersz = 10)
        {
            if (naWiersz <= 0) naWiersz = 10;

            for (int i = 0; i < t.Length; i++)
            {
                Console.Write($"{t[i],5}");
                if ((i + 1) % naWiersz == 0 || i == t.Length - 1)
                {
                    Console.WriteLine();
                }
            }
        }

        static void Drukuj(int[,] m)
        {
            for (int w = 0; w < m.GetLength(0); w++)
            {
                for (int k = 0; k < m.GetLength(1); k++)
                {
                    Console.Write($"{m[w, k],6}");
                }
                Console.WriteLine();
            }
        }

        static bool CzyPosortowana(int[] t)
        {
            for (int i = 1; i < t.Length; i++)
            {
                if (t[i - 1] > t[i]) return false;
            }
            return true;
        }

        static void Sortuj(int[] t)
        {
            // Sortowanie przez wstawianie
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

        static int SzukajBinarnie(int[] t, int x)
        {
            int lewy = 0;
            int prawy = t.Length - 1;

            while (lewy <= prawy)
            {
                int srodek = lewy + (prawy - lewy) / 2;
                if (t[srodek] == x) return srodek;
                if (t[srodek] < x) lewy = srodek + 1;
                else prawy = srodek - 1;
            }

            return -1;
        }
    }
}
