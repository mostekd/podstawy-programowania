/*
 * Polecenie 3. Odwracanie i przesuwanie elementów
 *
 * Napisz – bez używania metod klasy Array – fragmenty kodu, które:
 * (a) odwracają kolejność elementów tablicy „w miejscu” (zamiana elementów i oraz n−1−i),
 * (b) przesuwają cyklicznie elementy o jedną pozycję w prawo (ostatni staje się pierwszym),
 * (c) przesuwają cyklicznie o k pozycji. Wynik porównaj z Array.Reverse.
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

            int[] oryginal = { 10, 20, 30, 40, 50, 60, 70 };
            int n = oryginal.Length;

            Console.WriteLine("Tablica początkowa:          " + string.Join(" ", oryginal));

            // (a) Odwracanie tablicy "w miejscu" bez użycia metod klasy Array
            int[] doOdwrocenia = KopiujRecznie(oryginal);
            for (int i = 0; i < n / 2; i++)
            {
                int temp = doOdwrocenia[i];
                doOdwrocenia[i] = doOdwrocenia[n - 1 - i];
                doOdwrocenia[n - 1 - i] = temp;
            }
            Console.WriteLine("(a) Odwrócona ręcznie:       " + string.Join(" ", doOdwrocenia));

            // Porównanie z Array.Reverse
            int[] wzorzecReverse = KopiujRecznie(oryginal);
            Array.Reverse(wzorzecReverse);
            Console.WriteLine("    Array.Reverse:           " + string.Join(" ", wzorzecReverse));
            Console.WriteLine($"    Zgodność z Array.Reverse: {CzyRowne(doOdwrocenia, wzorzecReverse)}");

            // (b) Przesunięcie cykliczne o 1 pozycję w prawo
            int[] przesunietaO1 = KopiujRecznie(oryginal);
            if (n > 1)
            {
                int ostatni = przesunietaO1[n - 1];
                for (int i = n - 1; i > 0; i--)
                {
                    przesunietaO1[i] = przesunietaO1[i - 1];
                }
                przesunietaO1[0] = ostatni;
            }
            Console.WriteLine("(b) Przesunięta w prawo o 1: " + string.Join(" ", przesunietaO1));

            // (c) Przesunięcie cykliczne o k pozycji w prawo (algorytm trzech odwróceń w miejscu)
            int k;
            while (true)
            {
                Console.Write("Podaj liczbę pozycji k do przesunięcia w prawo: ");
                string? wejscie = Console.ReadLine();
                if (wejscie is null)
                {
                    k = 3;
                    Console.WriteLine("3");
                    break;
                }

                if (int.TryParse(wejscie, out k))
                {
                    break;
                }

                Console.WriteLine("Błąd! Podaj liczbę całkowitą.");
            }

            int[] przesunietaOK = KopiujRecznie(oryginal);
            if (n > 1)
            {
                int krok = ((k % n) + n) % n; // normalizacja dla ujemnych i dużych k
                if (krok > 0)
                {
                    OdwrocZakres(przesunietaOK, 0, n - 1);
                    OdwrocZakres(przesunietaOK, 0, krok - 1);
                    OdwrocZakres(przesunietaOK, krok, n - 1);
                }
            }

            Console.WriteLine($"(c) Przesunięta w prawo o {k}: " + string.Join(" ", przesunietaOK));
        }

        private static void OdwrocZakres(int[] t, int lewy, int prawy)
        {
            while (lewy < prawy)
            {
                (t[lewy], t[prawy]) = (t[prawy], t[lewy]);
                lewy++;
                prawy--;
            }
        }

        private static int[] KopiujRecznie(int[] zrodlo)
        {
            int[] kopia = new int[zrodlo.Length];
            for (int i = 0; i < zrodlo.Length; i++)
            {
                kopia[i] = zrodlo[i];
            }
            return kopia;
        }

        private static bool CzyRowne(int[] a, int[] b)
        {
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i]) return false;
            }
            return true;
        }
    }
}
