/*
 * Polecenie 7. Statystyka z params i krotką
 *
 * Napisz metodę (double Srednia, double Mediana, double OdchStd) Statystyka(params double[] dane).
 * Odchylenie standardowe oblicz ze wzoru σ = √(Σ(xᵢ − x̄)² / n).
 * Metoda nie może modyfikować tablicy przekazanej przez wywołującego (sortowanie do mediany
 * wykonaj na kopii!). Przetestuj wywołania Statystyka(2, 4, 4, 4, 5, 5, 7, 9) (σ = 2)
 * oraz z tablicą wylosowanych liczb.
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

            // Test 1: Dane z treści polecenia (oczekiwane: średnia = 5, mediana = 4,5, σ = 2)
            var wynik1 = Statystyka(2, 4, 4, 4, 5, 5, 7, 9);
            Console.WriteLine("Test 1 – Statystyka(2, 4, 4, 4, 5, 5, 7, 9):");
            Console.WriteLine($"  Średnia = {wynik1.Srednia:F2}, Mediana = {wynik1.Mediana:F2}, OdchStd (σ) = {wynik1.OdchStd:F2}");

            // Test 2: Tablica wylosowanych liczb i sprawdzenie, czy oryginał nie został zmieniony
            double[] losowe = new double[10];
            for (int i = 0; i < losowe.Length; i++)
            {
                losowe[i] = Math.Round(Random.Shared.NextDouble() * 100.0, 1);
            }

            string przed = string.Join("; ", losowe);
            var (srednia, mediana, odchStd) = Statystyka(losowe);
            string po = string.Join("; ", losowe);

            Console.WriteLine();
            Console.WriteLine("Test 2 – Tablica wylosowanych liczb:");
            Console.WriteLine($"  Oryginał przed: {przed}");
            Console.WriteLine($"  Oryginał po:    {po}");
            Console.WriteLine($"  Kolejność nienaruszona: {przed == po}");
            Console.WriteLine($"  Średnia = {srednia:F2}, Mediana = {mediana:F2}, OdchStd (σ) = {odchStd:F2}");
        }

        static (double Srednia, double Mediana, double OdchStd) Statystyka(params double[] dane)
        {
            if (dane == null || dane.Length == 0)
            {
                throw new ArgumentException("Należy przekazać co najmniej jedną liczbę.", nameof(dane));
            }

            int n = dane.Length;
            double suma = 0.0;
            foreach (double x in dane)
            {
                suma += x;
            }
            double srednia = suma / n;

            // Suma kwadratów odchyleń od średniej
            double sumaKwadratow = 0.0;
            foreach (double x in dane)
            {
                double roznica = x - srednia;
                sumaKwadratow += roznica * roznica;
            }
            double odchStd = Math.Sqrt(sumaKwadratow / n);

            // Sortowanie na niezależnej kopii, aby nie zmodyfikować tablicy wywołującego
            double[] kopia = (double[])dane.Clone();
            Array.Sort(kopia);

            double mediana = n % 2 == 1
                ? kopia[n / 2]
                : (kopia[n / 2 - 1] + kopia[n / 2]) / 2.0;

            return (srednia, mediana, odchStd);
        }
    }
}
