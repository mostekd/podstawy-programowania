/*
 * Polecenie 4. Całkowanie numeryczne
 *
 * Napisz metodę double Calka(double a, double b, int n = 1000) obliczającą metodą trapezów
 * całkę oznaczoną funkcji f(x) = x² + 2x na przedziale [a, b] (funkcję podcałkową zapisz jako
 * osobną metodę double F(double x)).
 * Porównaj wynik z wartością dokładną dla n = 10, 100, 1000, 10 000. Jak błąd zależy od n?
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

            const double A = 0.0;
            const double B = 3.0;

            // Funkcja pierwotna dla f(x) = x^2 + 2x to F_pierw(x) = x^3 / 3 + x^2
            double dokladna = Pierwotna(B) - Pierwotna(A);

            Console.WriteLine($"Całka oznaczona funkcji f(x) = x² + 2x na przedziale [{A}, {B}]");
            Console.WriteLine($"Wartość dokładna (analityczna): {dokladna:F10}");
            Console.WriteLine();
            Console.WriteLine($"{"n",8} | {"Przybliżenie",16} | {"Błąd bezwzględny",18}");
            Console.WriteLine(new string('-', 49));

            foreach (int n in new[] { 10, 100, 1_000, 10_000 })
            {
                double przyblizenie = Calka(A, B, n);
                double blad = Math.Abs(przyblizenie - dokladna);
                Console.WriteLine($"{n,8} | {przyblizenie,16:F10} | {blad,18:E4}");
            }

            Console.WriteLine();
            Console.WriteLine($"Wywołanie domyślne Calka({A}, {B}) [n=1000]: {Calka(A, B):F10}");
            Console.WriteLine();
            Console.WriteLine("Wniosek: W metodzie trapezów błąd maleje kwadratowo wraz ze wzrostem liczby przedziałów n");
            Console.WriteLine("(zależność O(1/n²)): 10-krotne zwiększenie n zmniejsza błąd około 100-krotnie.");
        }

        static double F(double x) => x * x + 2.0 * x;

        static double Pierwotna(double x) => (x * x * x) / 3.0 + x * x;

        static double Calka(double a, double b, int n = 1000)
        {
            if (n <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(n), "Liczba podprzedziałów n musi być dodatnia.");
            }

            double h = (b - a) / n;
            double suma = 0.5 * (F(a) + F(b));

            for (int i = 1; i < n; i++)
            {
                double x = a + i * h;
                suma += F(x);
            }

            return suma * h;
        }
    }
}
