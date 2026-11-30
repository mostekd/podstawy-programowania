/*
 * Polecenie 2. Refaktoryzacja programu z ćwiczenia 1
 *
 * Weź program „Kalkulator z menu” z ćwiczenia 1 (polecenie 20) i przebuduj go tak, aby metoda Main
 * zawierała wyłącznie pętlę główną i instrukcję switch, a każda operacja była osobną metodą
 * (WyswietlMenu(), Dodawanie(), …). Do wczytywania danych użyj metod z listingu 3.2.
 * Porównaj liczbę linii i czytelność obu wersji.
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

            // W zrefaktoryzowanej wersji metoda Main jest bardzo krótka i czytelna –
            // zawiera wyłącznie pętlę główną oraz dyspozycję wyboru przez switch.
            bool dziala = true;
            while (dziala)
            {
                WyswietlMenu();
                int wybor = WczytajInt("Wybór (0–6): ", 0, 6);

                switch (wybor)
                {
                    case 1: Dodawanie(); break;
                    case 2: Odejmowanie(); break;
                    case 3: Mnozenie(); break;
                    case 4: Dzielenie(); break;
                    case 5: Potegowanie(); break;
                    case 6: Pierwiastkowanie(); break;
                    case 0: dziala = false; continue;
                }

                PauzaICzyscEkran();
            }

            Console.WriteLine("Do widzenia.");
        }

        static void WyswietlMenu()
        {
            Console.WriteLine("=== KALKULATOR (WERSJA ZREFAKTORYZOWANA) ===");
            Console.WriteLine("1 – suma");
            Console.WriteLine("2 – różnica");
            Console.WriteLine("3 – iloczyn");
            Console.WriteLine("4 – iloraz");
            Console.WriteLine("5 – potęga");
            Console.WriteLine("6 – pierwiastek");
            Console.WriteLine("0 – koniec");
        }

        static void Dodawanie()
        {
            double a = WczytajDouble("Podaj pierwszą liczbę: ");
            double b = WczytajDouble("Podaj drugą liczbę: ");
            Console.WriteLine($"Wynik: {a} + {b} = {a + b}");
        }

        static void Odejmowanie()
        {
            double a = WczytajDouble("Podaj odjemną: ");
            double b = WczytajDouble("Podaj odjemnik: ");
            Console.WriteLine($"Wynik: {a} - {b} = {a - b}");
        }

        static void Mnozenie()
        {
            double a = WczytajDouble("Podaj pierwszy czynnik: ");
            double b = WczytajDouble("Podaj drugi czynnik: ");
            Console.WriteLine($"Wynik: {a} * {b} = {a * b}");
        }

        static void Dzielenie()
        {
            double a = WczytajDouble("Podaj dzielną: ");
            double b = WczytajDouble("Podaj dzielnik: ");
            if (Math.Abs(b) < 1e-12)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Błąd: nie można dzielić przez zero!");
                Console.ResetColor();
                return;
            }
            Console.WriteLine($"Wynik: {a} / {b} = {a / b}");
        }

        static void Potegowanie()
        {
            double a = WczytajDouble("Podaj podstawę potęgi: ");
            double b = WczytajDouble("Podaj wykładnik: ");
            Console.WriteLine($"Wynik: {a}^{b} = {Math.Pow(a, b)}");
        }

        static void Pierwiastkowanie()
        {
            double a = WczytajDouble("Podaj liczbę do spierwiastkowania: ");
            if (a < 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Błąd: nie można obliczyć pierwiastka rzeczywistego z liczby ujemnej!");
                Console.ResetColor();
                return;
            }
            Console.WriteLine($"Wynik: √{a} = {Math.Sqrt(a)}");
        }

        static void PauzaICzyscEkran()
        {
            Console.WriteLine();
            Console.WriteLine("Naciśnij dowolny klawisz, aby kontynuować...");
            if (!Console.IsInputRedirected)
            {
                Console.ReadKey(true);
            }
            if (!Console.IsOutputRedirected)
            {
                Console.Clear();
            }
        }

        // Uniwersalne metody pomocnicze z listingu 3.2
        static int WczytajInt(string komunikat, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                Console.Write(komunikat);
                string? wejscie = Console.ReadLine();
                if (wejscie is null) return 0;

                if (int.TryParse(wejscie, out int wynik) && wynik >= min && wynik <= max)
                {
                    return wynik;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  Błąd! Podaj liczbę całkowitą z zakresu {min}..{max}.");
                Console.ResetColor();
            }
        }

        static double WczytajDouble(string komunikat)
        {
            Console.Write(komunikat);
            while (true)
            {
                string? wejscie = Console.ReadLine();
                if (wejscie is null) return 0.0;

                if (double.TryParse(wejscie, out double wynik))
                {
                    return wynik;
                }

                Console.Write("  To nie jest liczba, spróbuj ponownie: ");
            }
        }
    }
}
