/*
 * Polecenie 8. Dziennik ocen w tablicy postrzępionej
 *
 * Grupa liczy 5 studentów; każdy ma inną liczbę ocen (od 2 do 6 – liczbę ocen i same oceny losuj).
 * Zapisz oceny w tablicy double[][], wyświetl je wierszami, a dla każdego studenta oblicz średnią.
 * Wskaż studenta z najwyższą średnią.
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

            const int LiczbaStudentow = 5;
            double[] mozliweOceny = { 2.0, 3.0, 3.5, 4.0, 4.5, 5.0 };

            double[][] dziennik = new double[LiczbaStudentow][];
            double[] srednie = new double[LiczbaStudentow];

            int najlepszyIndeks = 0;
            double najwyzszaSrednia = double.MinValue;

            for (int s = 0; s < LiczbaStudentow; s++)
            {
                int liczbaOcen = Random.Shared.Next(2, 7); // od 2 do 6 ocen
                dziennik[s] = new double[liczbaOcen];

                double suma = 0.0;
                for (int i = 0; i < liczbaOcen; i++)
                {
                    double ocena = mozliweOceny[Random.Shared.Next(0, mozliweOceny.Length)];
                    dziennik[s][i] = ocena;
                    suma += ocena;
                }

                srednie[s] = suma / liczbaOcen;
                if (srednie[s] > najwyzszaSrednia)
                {
                    najwyzszaSrednia = srednie[s];
                    najlepszyIndeks = s;
                }
            }

            Console.WriteLine("=== Dziennik ocen studentów ===");
            for (int s = 0; s < LiczbaStudentow; s++)
            {
                Console.Write($"Student {s + 1}: ");
                foreach (double ocena in dziennik[s])
                {
                    Console.Write($"{ocena,4:F1}");
                }
                Console.WriteLine($"  | średnia = {srednie[s]:F2} (liczba ocen: {dziennik[s].Length})");
            }

            Console.WriteLine();
            Console.WriteLine($"Najwyższa średnia: Student {najlepszyIndeks + 1} ({najwyzszaSrednia:F2})");
        }
    }
}
