/*
 * Polecenie 2. Histogram ocen
 *
 * Wylosuj 30 ocen z zestawu {2; 3; 3,5; 4; 4,5; 5} (wskazówka: losuj indeks tablicy zawierającej
 * możliwe oceny). Oblicz średnią, liczbę ocen niedostatecznych i procent zaliczeń.
 * Wyświetl histogram, w którym liczba gwiazdek odpowiada liczbie wystąpień danej oceny.
 * Liczby wystąpień przechowuj w tablicy liczników, a nie w sześciu osobnych zmiennych.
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

            const int LiczbaOcen = 30;
            double[] mozliweOceny = { 2.0, 3.0, 3.5, 4.0, 4.5, 5.0 };
            int[] liczniki = new int[mozliweOceny.Length];
            double[] wylosowaneOceny = new double[LiczbaOcen];

            double suma = 0.0;
            int liczbaNiedostatecznych = 0;

            for (int i = 0; i < LiczbaOcen; i++)
            {
                int indeks = Random.Shared.Next(0, mozliweOceny.Length);
                double ocena = mozliweOceny[indeks];

                wylosowaneOceny[i] = ocena;
                liczniki[indeks]++;
                suma += ocena;

                if (ocena < 3.0)
                {
                    liczbaNiedostatecznych++;
                }
            }

            double srednia = suma / LiczbaOcen;
            int liczbaZaliczen = LiczbaOcen - liczbaNiedostatecznych;
            double procentZaliczen = (double)liczbaZaliczen / LiczbaOcen * 100.0;

            Console.WriteLine("Wylosowane oceny:");
            Console.WriteLine(string.Join("; ", wylosowaneOceny));
            Console.WriteLine();
            Console.WriteLine($"Średnia ocen:                {srednia:F2}");
            Console.WriteLine($"Liczba ocen niedostatecznych: {liczbaNiedostatecznych}");
            Console.WriteLine($"Procent zaliczeń:            {procentZaliczen:F1}%");
            Console.WriteLine();
            Console.WriteLine("Histogram ocen:");

            for (int i = 0; i < mozliweOceny.Length; i++)
            {
                string gwiazdki = new string('*', liczniki[i]);
                Console.WriteLine($"{mozliweOceny[i],3:F1} | {gwiazdki} ({liczniki[i]})");
            }
        }
    }
}
