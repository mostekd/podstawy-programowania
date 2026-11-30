/*
 * Polecenie 18. Odporny kalkulator
 *
 * Napisz metodę double Oblicz(string wyrazenie) przyjmującą wyrażenie w postaci liczba operator liczba
 * (np. 12,5 * 3). Metoda dzieli tekst metodą Split, konwertuje liczby, wykonuje działanie i zgłasza wyjątki:
 * FormatException – błędny format, DivideByZeroException – dzielenie przez zero (sprawdź jawnie,
 * bo dla double wyjątek nie wystąpi sam), ArgumentException – nieznany operator.
 * W Main w pętli wczytuj wyrażenia i obsługuj każdy typ wyjątku osobnym blokiem catch.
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

            Console.WriteLine("=== Odporny kalkulator ===");
            Console.WriteLine("Wpisuj wyrażenia w postaci: liczba operator liczba (np. 12,5 * 3)");
            Console.WriteLine("Dozwolone operatory: +  -  *  /. Pusty wiersz lub 'koniec' zamyka program.");

            while (true)
            {
                Console.Write("\nWyrażenie: ");
                string? wejscie = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(wejscie) ||
                    wejscie.Trim().Equals("koniec", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                try
                {
                    double wynik = Oblicz(wejscie);
                    Console.WriteLine($"Wynik: {wynik}");
                }
                catch (FormatException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Błąd formatu (FormatException): {ex.Message}");
                    Console.ResetColor();
                }
                catch (DivideByZeroException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Błąd arytmetyczny (DivideByZeroException): {ex.Message}");
                    Console.ResetColor();
                }
                catch (ArgumentException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Niepoprawny operator (ArgumentException): {ex.Message}");
                    Console.ResetColor();
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Nieoczekiwany błąd ({ex.GetType().Name}): {ex.Message}");
                    Console.ResetColor();
                }
            }

            Console.WriteLine("Zakończono działanie kalkulatora.");
        }

        static double Oblicz(string wyrazenie)
        {
            if (string.IsNullOrWhiteSpace(wyrazenie))
            {
                throw new FormatException("Wyrażenie nie może być puste.");
            }

            string[] czesci = wyrazenie.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (czesci.Length != 3)
            {
                throw new FormatException("Wyrażenie musi składać się z trzech elementów oddzielonych spacją: <liczba> <operator> <liczba>.");
            }

            if (!double.TryParse(czesci[0], out double a) || !double.TryParse(czesci[2], out double b))
            {
                throw new FormatException("Co najmniej jeden z argumentów nie jest poprawną liczbą rzeczywistą.");
            }

            string op = czesci[1];
            switch (op)
            {
                case "+":
                    return a + b;
                case "-":
                    return a - b;
                case "*":
                    return a * b;
                case "/":
                    if (Math.Abs(b) == 0.0)
                    {
                        throw new DivideByZeroException("Nie można dzielić przez zero.");
                    }
                    return a / b;
                default:
                    throw new ArgumentException($"Nieznany operator '{op}'. Dozwolone operatory to: +, -, *, /.");
            }
        }
    }
}
