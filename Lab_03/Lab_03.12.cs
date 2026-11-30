/*
 * Polecenie 12. Wieże Hanoi z licznikiem
 *
 * Uruchom metodę Hanoi dla n = 3, 4 i 5. Dodaj licznik ruchów (zmienna statyczna klasy lub parametr ref)
 * i sprawdź, czy liczba ruchów wynosi 2ⁿ − 1. Ile lat zajęłoby przeniesienie 64 krążków, wykonując
 * jeden ruch na sekundę?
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

            foreach (int n in new[] { 3, 4, 5 })
            {
                Console.WriteLine($"=== Wieże Hanoi dla n = {n} krążków ===");
                long licznikRuchow = 0;
                Hanoi(n, 'A', 'C', 'B', ref licznikRuchow);

                long wzor = (1L << n) - 1;
                Console.WriteLine($"Wykonano ruchów: {licznikRuchow}, wzór 2^{n} - 1 = {wzor} (zgodność: {licznikRuchow == wzor})");
                Console.WriteLine();
            }

            // Obliczenie czasu dla 64 krążków (1 ruch = 1 sekunda)
            // 2^64 - 1 mieści się dokładnie w ulong.MaxValue
            ulong ruchy64 = ulong.MaxValue;
            double sekundyWRoku = 365.25 * 24.0 * 3600.0;
            double lata = ruchy64 / sekundyWRoku;

            Console.WriteLine("Analiza dla n = 64 krążków (przy tempie 1 ruch na sekundę):");
            Console.WriteLine($"- Liczba ruchów (2^64 - 1): {ruchy64:N0}");
            Console.WriteLine($"- Czas wykonania w latach:  {lata:E3} lat (ok. {lata / 1_000_000_000.0:F1} mld lat!)");
            Console.WriteLine("  (Dla porównania: szacowany wiek Wszechświata to ok. 13,8 mld lat).");
        }

        static void Hanoi(int n, char z, char na, char przez, ref long licznik)
        {
            if (n == 0)
            {
                return;
            }

            Hanoi(n - 1, z, przez, na, ref licznik);
            licznik++;
            Console.WriteLine($"  ruch {licznik,2}: krążek {n}: {z} -> {na}");
            Hanoi(n - 1, przez, na, z, ref licznik);
        }
    }
}
