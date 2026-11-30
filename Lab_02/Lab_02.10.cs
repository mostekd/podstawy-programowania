/*
 * Polecenie 10. Eksperyment z referencjami
 *
 * Przepisz listing 2.7 i wykonaj go krokowo. W oknie Watch obserwuj t1, t2, t3.
 * Następnie dopisz:
 * (a) tablicę postrzępioną int[][] a = { new[] {1, 2}, new[] {3, 4} };,
 * (b) jej kopię b = (int[][])a.Clone();,
 * (c) zmianę b[0][0] = 100;.
 * Wyjaśnij, dlaczego zmieniła się również wartość a[0][0], i napisz kod kopii głębokiej.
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

            // --- Część 1: Listing 2.7 ---
            int valA = 10;
            int valB = valA;
            valB = 99;
            Console.WriteLine($"Typ wartościowy: valA = {valA}, valB = {valB}");

            int[] t1 = { 1, 2, 3 };
            int[] t2 = t1; // kopiowana jest referencja (adres) – obie zmienne wskazują tę samą tablicę
            t2[0] = 99;
            Console.WriteLine($"Po t2[0] = 99: t1[0] = {t1[0]}, ReferenceEquals(t1, t2) = {ReferenceEquals(t1, t2)}");

            int[] t3 = (int[])t1.Clone(); // niezależna kopia tablicy typów wartościowych
            t3[1] = -5;
            Console.WriteLine($"Po t3[1] = -5: t1[1] = {t1[1]}, t3[1] = {t3[1]}");

            int[] x = { 1, 2 }, y = { 1, 2 };
            Console.WriteLine($"x == y (porównanie referencji): {x == y}");
            Console.WriteLine($"SequenceEqual (porównanie zawartości): {x.AsSpan().SequenceEqual(y)}");

            // --- Część 2: Kopia płytka vs głęboka dla tablicy postrzępionej ---
            Console.WriteLine();
            int[][] a = { new[] { 1, 2 }, new[] { 3, 4 } };

            // Kopia płytka – kopiuje tylko tablicę zewnętrzną (referencje do wierszy pozostają te same!)
            int[][] b = (int[][])a.Clone();
            b[0][0] = 100;

            Console.WriteLine($"Po zmianie b[0][0] = 100 (kopia płytka): a[0][0] = {a[0][0]}, b[0][0] = {b[0][0]}");
            Console.WriteLine("Wyjaśnienie: a.Clone() kopiuje jedynie referencje do wewnętrznych tablic (wierszy),");
            Console.WriteLine("dlatego a[0] i b[0] nadal wskazują ten sam obiekt w pamięci.");

            // Kopia głęboka – osobne skopiowanie każdego wiersza
            int[][] kopiaGleboka = new int[a.Length][];
            for (int i = 0; i < a.Length; i++)
            {
                kopiaGleboka[i] = (int[])a[i].Clone();
            }

            kopiaGleboka[0][0] = 999;
            Console.WriteLine($"Po zmianie kopiaGleboka[0][0] = 999: a[0][0] = {a[0][0]}, kopiaGleboka[0][0] = {kopiaGleboka[0][0]}");
        }
    }
}
