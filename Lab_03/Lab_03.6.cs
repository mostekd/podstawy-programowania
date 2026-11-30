/*
 * Polecenie 6. Równanie kwadratowe jako metoda
 *
 * Przenieś rozwiązywanie równania kwadratowego z ćwiczenia 1 do metody
 * int RozwiazRownanie(double a, double b, double c, out double x1, out double x2),
 * która zwraca liczbę pierwiastków (0, 1, 2; dla a = 0 – równanie liniowe; −1 dla nieskończenie
 * wielu rozwiązań), a pierwiastki przekazuje parametrami out.
 * Następnie napisz drugą wersję zwracającą krotkę (int Liczba, double X1, double X2).
 * Która wersja jest wygodniejsza w użyciu?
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

            // Przykładowe testy wszystkich przypadków
            (double A, double B, double C)[] przypadki =
            {
                (1, -5, 6),   // 2 pierwiastki: 2, 3
                (1, -4, 4),   // 1 pierwiastek podwójny: 2
                (1, 0, 1),    // 0 pierwiastków rzeczywistych
                (0, 2, -6),   // równanie liniowe: 3
                (0, 0, 5),    // sprzeczne: 0
                (0, 0, 0)     // tożsamościowe: -1
            };

            Console.WriteLine("=== Porównanie wersji z parametrami out oraz z krotką ===");
            foreach (var (a, b, c) in przypadki)
            {
                Console.WriteLine($"\nRównanie: {a}x² + {b}x + {c} = 0");

                int ileOut = RozwiazRownanie(a, b, c, out double x1, out double x2);
                WypiszWynik("Wersja out   ", ileOut, x1, x2);

                var wynikKrotka = RozwiazRownanieKrotka(a, b, c);
                WypiszWynik("Wersja krotka", wynikKrotka.Liczba, wynikKrotka.X1, wynikKrotka.X2);
            }

            // Interaktywne wywołanie z walidacją TryParse
            Console.WriteLine();
            Console.WriteLine("=== Rozwiąż własne równanie ===");
            if (TryWczytajDouble("Podaj a: ", out double ua) &&
                TryWczytajDouble("Podaj b: ", out double ub) &&
                TryWczytajDouble("Podaj c: ", out double uc))
            {
                var (liczba, rx1, rx2) = RozwiazRownanieKrotka(ua, ub, uc);
                WypiszWynik("Wynik", liczba, rx1, rx2);
            }

            Console.WriteLine();
            Console.WriteLine("Która wersja jest wygodniejsza?");
            Console.WriteLine("Wersja zwracająca krotkę z nazwanymi polami jest czytelniejsza i wygodniejsza w użyciu");
            Console.WriteLine("(nie trzeba wcześniej deklarować zmiennych out ani pisać modyfikatora out przy wywołaniu).");
        }

        static int RozwiazRownanie(double a, double b, double c, out double x1, out double x2)
        {
            const double Epsilon = 1e-9;
            x1 = double.NaN;
            x2 = double.NaN;

            if (Math.Abs(a) < Epsilon)
            {
                if (Math.Abs(b) < Epsilon)
                {
                    return Math.Abs(c) < Epsilon ? -1 : 0;
                }

                x1 = -c / b;
                return 1;
            }

            double delta = b * b - 4.0 * a * c;

            if (delta > Epsilon)
            {
                double sqrtDelta = Math.Sqrt(delta);
                x1 = (-b - sqrtDelta) / (2.0 * a);
                x2 = (-b + sqrtDelta) / (2.0 * a);
                return 2;
            }

            if (Math.Abs(delta) <= Epsilon)
            {
                x1 = -b / (2.0 * a);
                return 1;
            }

            return 0;
        }

        static (int Liczba, double X1, double X2) RozwiazRownanieKrotka(double a, double b, double c)
        {
            int liczba = RozwiazRownanie(a, b, c, out double x1, out double x2);
            return (liczba, x1, x2);
        }

        static void WypiszWynik(string etykieta, int liczba, double x1, double x2)
        {
            switch (liczba)
            {
                case -1:
                    Console.WriteLine($"  {etykieta}: nieskończenie wiele rozwiązań.");
                    break;
                case 0:
                    Console.WriteLine($"  {etykieta}: brak rozwiązań rzeczywistych.");
                    break;
                case 1:
                    Console.WriteLine($"  {etykieta}: 1 rozwiązanie: x = {x1:F3}");
                    break;
                case 2:
                    Console.WriteLine($"  {etykieta}: 2 rozwiązania: x1 = {x1:F3}, x2 = {x2:F3}");
                    break;
            }
        }

        static bool TryWczytajDouble(string komunikat, out double wartosc)
        {
            while (true)
            {
                Console.Write(komunikat);
                string? wejscie = Console.ReadLine();
                if (wejscie is null)
                {
                    wartosc = 0.0;
                    return false;
                }

                if (double.TryParse(wejscie, out wartosc))
                {
                    return true;
                }

                Console.WriteLine("Błąd! Podaj poprawną liczbę rzeczywistą.");
            }
        }
    }
}
