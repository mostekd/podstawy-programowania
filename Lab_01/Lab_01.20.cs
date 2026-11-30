/*
 * Polecenie 20. Kalkulator z menu
 *
 * Na podstawie listingu 1.19 napisz kalkulator z menu: 1 – suma, 2 – różnica, 3 – iloczyn,
 * 4 – iloraz, 5 – potęga, 6 – pierwiastek, 0 – koniec.
 * Wszystkie dane wczytuj z walidacją (pętla do…while z TryParse).
 * Obsłuż dzielenie przez zero i pierwiastek z liczby ujemnej.
 * Po każdej operacji program czeka na naciśnięcie klawisza i czyści ekran (Console.Clear()).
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

            bool dziala = true;
            while (dziala)
            {
                Console.WriteLine("=== KALKULATOR ===");
                Console.WriteLine("1 – suma");
                Console.WriteLine("2 – różnica");
                Console.WriteLine("3 – iloczyn");
                Console.WriteLine("4 – iloraz");
                Console.WriteLine("5 – potęga");
                Console.WriteLine("6 – pierwiastek");
                Console.WriteLine("0 – koniec");

                int wybor;
                bool poprawnyWybor;
                do
                {
                    Console.Write("Wybór (0–6): ");
                    string? wejscie = Console.ReadLine();
                    if (wejscie is null)
                    {
                        return;
                    }

                    poprawnyWybor = int.TryParse(wejscie, out wybor) && wybor >= 0 && wybor <= 6;
                    if (!poprawnyWybor)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Błąd! Wybierz numer opcji z zakresu 0–6.");
                        Console.ResetColor();
                    }
                } while (!poprawnyWybor);

                if (wybor == 0)
                {
                    dziala = false;
                    continue;
                }

                double a, b;
                switch (wybor)
                {
                    case 1:
                        a = WczytajDouble("Podaj pierwszą liczbę: ");
                        b = WczytajDouble("Podaj drugą liczbę: ");
                        Console.WriteLine($"Wynik: {a} + {b} = {a + b}");
                        break;

                    case 2:
                        a = WczytajDouble("Podaj odjemną: ");
                        b = WczytajDouble("Podaj odjemnik: ");
                        Console.WriteLine($"Wynik: {a} - {b} = {a - b}");
                        break;

                    case 3:
                        a = WczytajDouble("Podaj pierwszy czynnik: ");
                        b = WczytajDouble("Podaj drugi czynnik: ");
                        Console.WriteLine($"Wynik: {a} * {b} = {a * b}");
                        break;

                    case 4:
                        a = WczytajDouble("Podaj dzielną: ");
                        b = WczytajDouble("Podaj dzielnik: ");
                        if (Math.Abs(b) < 1e-12)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Błąd: nie można dzielić przez zero!");
                            Console.ResetColor();
                        }
                        else
                        {
                            Console.WriteLine($"Wynik: {a} / {b} = {a / b}");
                        }
                        break;

                    case 5:
                        a = WczytajDouble("Podaj podstawę potęgi: ");
                        b = WczytajDouble("Podaj wykładnik: ");
                        Console.WriteLine($"Wynik: {a}^{b} = {Math.Pow(a, b)}");
                        break;

                    case 6:
                        a = WczytajDouble("Podaj liczbę do spierwiastkowania: ");
                        if (a < 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Błąd: nie można obliczyć pierwiastka rzeczywistego z liczby ujemnej!");
                            Console.ResetColor();
                        }
                        else
                        {
                            Console.WriteLine($"Wynik: √{a} = {Math.Sqrt(a)}");
                        }
                        break;
                }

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

            Console.WriteLine("Do widzenia.");
        }

        private static double WczytajDouble(string komunikat)
        {
            double liczba;
            bool poprawna;
            do
            {
                Console.Write(komunikat);
                string? wejscie = Console.ReadLine();
                if (wejscie is null)
                {
                    return 0.0;
                }

                poprawna = double.TryParse(wejscie, out liczba);
                if (!poprawna)
                {
                    Console.WriteLine("To nie jest poprawna liczba. Spróbuj ponownie.");
                }
            } while (!poprawna);

            return liczba;
        }
    }
}
