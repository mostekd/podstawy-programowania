/*
 * Polecenie 10. Równanie kwadratowe – wersja kompletna
 *
 * Napisz program rozwiązujący równanie ax² + bx + c = 0. Współczynniki wczytaj za pomocą TryParse.
 * Program musi obsłużyć wszystkie przypadki:
 * - a = 0 – równanie liniowe bx + c = 0 (w tym: brak rozwiązań, nieskończenie wiele rozwiązań),
 * - Δ > 0 – dwa pierwiastki, Δ = 0 – jeden pierwiastek podwójny, Δ < 0 – brak pierwiastków rzeczywistych
 *   (dla chętnych: wyświetl pierwiastki zespolone w postaci p ± qi).
 * Wyniki wyświetl z dokładnością do 3 miejsc po przecinku. Porównując Δ z zerem, zastanów się nad
 * problemem precyzji liczb double.
 */

using System;
using System.Text;

namespace Lab01
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Tolerancja do porównywania wartości zmiennoprzecinkowych z zerem
            const double Epsilon = 1e-9;

            double a, b, c;

            while (true)
            {
                Console.Write("Podaj współczynnik a: ");
                string? wejscie = Console.ReadLine();
                if (wejscie is null) return;
                if (double.TryParse(wejscie, out a)) break;
                Console.WriteLine("Błąd! Podaj poprawną liczbę rzeczywistą.");
            }

            while (true)
            {
                Console.Write("Podaj współczynnik b: ");
                string? wejscie = Console.ReadLine();
                if (wejscie is null) return;
                if (double.TryParse(wejscie, out b)) break;
                Console.WriteLine("Błąd! Podaj poprawną liczbę rzeczywistą.");
            }

            while (true)
            {
                Console.Write("Podaj współczynnik c: ");
                string? wejscie = Console.ReadLine();
                if (wejscie is null) return;
                if (double.TryParse(wejscie, out c)) break;
                Console.WriteLine("Błąd! Podaj poprawną liczbę rzeczywistą.");
            }

            Console.WriteLine();
            Console.WriteLine($"Równanie: {a:F3}x² + {b:F3}x + {c:F3} = 0");

            // Przypadek a == 0 (z tolerancją) -> równanie liniowe bx + c = 0
            if (Math.Abs(a) < Epsilon)
            {
                if (Math.Abs(b) < Epsilon)
                {
                    if (Math.Abs(c) < Epsilon)
                    {
                        Console.WriteLine("Równanie tożsamościowe: nieskończenie wiele rozwiązań.");
                    }
                    else
                    {
                        Console.WriteLine("Równanie sprzeczne: brak rozwiązań.");
                    }
                }
                else
                {
                    double x = -c / b;
                    Console.WriteLine($"Równanie liniowe. Jedno rozwiązanie: x = {x:F3}");
                }

                return;
            }

            // Równanie kwadratowe: obliczamy wyróżnik delta = b^2 - 4ac
            double delta = b * b - 4.0 * a * c;
            Console.WriteLine($"Wyróżnik Δ = {delta:F6}");

            // Porównanie Δ z zerem z tolerancją Epsilon ze względu na błędy reprezentacji double
            if (delta > Epsilon)
            {
                double sqrtDelta = Math.Sqrt(delta);
                double x1 = (-b - sqrtDelta) / (2.0 * a);
                double x2 = (-b + sqrtDelta) / (2.0 * a);
                Console.WriteLine($"Dwa pierwiastki rzeczywiste: x1 = {x1:F3}, x2 = {x2:F3}");
            }
            else if (Math.Abs(delta) <= Epsilon)
            {
                double x0 = -b / (2.0 * a);
                Console.WriteLine($"Jeden pierwiastek podwójny: x0 = {x0:F3}");
            }
            else
            {
                double czescRzeczywista = -b / (2.0 * a);
                double czescUrojona = Math.Sqrt(-delta) / (2.0 * Math.Abs(a));
                Console.WriteLine("Brak pierwiastków rzeczywistych.");
                Console.WriteLine($"Pierwiastki zespolone: x1 = {czescRzeczywista:F3} - {czescUrojona:F3}i, x2 = {czescRzeczywista:F3} + {czescUrojona:F3}i");
            }
        }
    }
}
