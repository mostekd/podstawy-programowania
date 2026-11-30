/*
 * Polecenie 15. Wyszukiwanie z licznikiem porównań
 *
 * Utwórz posortowaną tablicę 1 000 000 liczb parzystych (0, 2, 4, …).
 * Dla 10 losowych wartości szukanych wywołaj wyszukiwanie liniowe i binarne, zliczając liczbę
 * porównań w każdym z nich (dodaj licznik do metod).
 * Wyświetl wyniki w tabeli i porównaj z teoretycznym log₂ n ≈ 20.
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

            const int N = 1_000_000;
            int[] tablica = new int[N];
            for (int i = 0; i < N; i++)
            {
                tablica[i] = i * 2;
            }

            Console.WriteLine($"Utworzono posortowaną tablicę {N:N0} liczb parzystych (0..{tablica[^1]:N0}).");
            Console.WriteLine($"Teoretyczna maksymalna liczba kroków wyszukiwania binarnego: log₂({N:N0}) ≈ {Math.Log2(N):F2} (≈ 20)");
            Console.WriteLine();

            Console.WriteLine($"{"Szukana",10} | {"Indeks",8} | {"Liniowe [por.]",16} | {"Binarne [por.]",16}");
            Console.WriteLine(new string('-', 59));

            long sumaLiniowe = 0;
            long sumaBinarne = 0;
            const int LiczbaTestow = 10;

            for (int t = 0; t < LiczbaTestow; t++)
            {
                // Zakres obejmuje wartości występujące (parzyste) i nieobecne (nieparzyste)
                int szukana = Random.Shared.Next(0, N * 2);

                int idxLin = SzukajLiniowo(tablica, szukana, out int porLin);
                int idxBin = SzukajBinarnie(tablica, szukana, out int porBin);

                sumaLiniowe += porLin;
                sumaBinarne += porBin;

                string wynikIndeks = idxLin == idxBin ? idxBin.ToString() : "BŁĄD";
                Console.WriteLine($"{szukana,10} | {wynikIndeks,8} | {porLin,16:N0} | {porBin,16:N0}");
            }

            Console.WriteLine(new string('-', 59));
            Console.WriteLine($"Średnia porównań -> liniowe: {(double)sumaLiniowe / LiczbaTestow:N1}, binarne: {(double)sumaBinarne / LiczbaTestow:F1}");
        }

        private static int SzukajLiniowo(int[] t, int szukana, out int porownania)
        {
            porownania = 0;
            for (int i = 0; i < t.Length; i++)
            {
                porownania++;
                if (t[i] == szukana)
                {
                    return i;
                }
            }
            return -1;
        }

        private static int SzukajBinarnie(int[] t, int szukana, out int porownania)
        {
            porownania = 0;
            int lewy = 0;
            int prawy = t.Length - 1;

            while (lewy <= prawy)
            {
                int srodek = lewy + (prawy - lewy) / 2;
                porownania++;

                if (t[srodek] == szukana)
                {
                    return srodek;
                }

                if (t[srodek] < szukana)
                {
                    lewy = srodek + 1;
                }
                else
                {
                    prawy = srodek - 1;
                }
            }

            return -1;
        }
    }
}
