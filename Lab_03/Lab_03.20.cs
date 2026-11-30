/*
 * Polecenie 20. Kalkulator wyrażeń z nawiasami
 *
 * Rozbuduj odporny kalkulator tak, aby obliczał wyrażenia z wieloma działaniami, priorytetami
 * i nawiasami, np. 2 * (3 + 4) - 10 / 5. Zastosuj metodę rekurencyjnego zejścia
 * (metody Wyrazenie(), Skladnik(), Czynnik() wywołujące się nawzajem) albo algorytm stacji
 * rozrządowej Dijkstry ze stosem (ćwiczenie 2).
 */

using System;
using System.Globalization;
using System.Text;

namespace Lab03
{
    class Program
    {
        private static string tekstWejsciowy = string.Empty;
        private static int pozycja = 0;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Automatyczne testy wbudowane
            string[] testy =
            {
                "2 * (3 + 4) - 10 / 5",
                "(12,5 + 2.5) / 3",
                "-5 + 3 * (2 + 8)",
                "10 / (2 - 2)",
                "2 * (3 + 4"
            };

            Console.WriteLine("=== Przykładowe testy parsera wyrażeń (rekurencyjne zejście) ===");
            foreach (string test in testy)
            {
                UruchomIZaprezentuj(test);
            }

            // Tryb interaktywny
            Console.WriteLine();
            Console.WriteLine("Wpisz własne wyrażenie arytmetyczne (obsługa +, -, *, / i nawiasów; pusty wiersz kończy):");
            while (true)
            {
                Console.Write("\nWyrażenie: ");
                string? wejscie = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(wejscie))
                {
                    break;
                }

                UruchomIZaprezentuj(wejscie);
            }

            Console.WriteLine("Do widzenia.");
        }

        static void UruchomIZaprezentuj(string wyrazenie)
        {
            try
            {
                double wynik = ObliczWyrazenie(wyrazenie);
                Console.WriteLine($"  {wyrazenie} = {wynik}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"  {wyrazenie} -> Błąd formatu: {ex.Message}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"  {wyrazenie} -> Błąd dzielenia przez zero: {ex.Message}");
            }
        }

        static double ObliczWyrazenie(string wyrazenie)
        {
            if (string.IsNullOrWhiteSpace(wyrazenie))
            {
                throw new FormatException("Wyrażenie jest puste.");
            }

            tekstWejsciowy = wyrazenie;
            pozycja = 0;

            double wynik = Wyrazenie();
            PominSpacje();

            if (pozycja < tekstWejsciowy.Length)
            {
                throw new FormatException($"Nieoczekiwany znak '{tekstWejsciowy[pozycja]}' na pozycji {pozycja + 1}.");
            }

            return wynik;
        }

        // Wyrazenie := Skladnik { ('+' | '-') Skladnik }
        static double Wyrazenie()
        {
            double wartosc = Skladnik();

            while (true)
            {
                PominSpacje();
                if (pozycja < tekstWejsciowy.Length && tekstWejsciowy[pozycja] == '+')
                {
                    pozycja++;
                    wartosc += Skladnik();
                }
                else if (pozycja < tekstWejsciowy.Length && tekstWejsciowy[pozycja] == '-')
                {
                    pozycja++;
                    wartosc -= Skladnik();
                }
                else
                {
                    break;
                }
            }

            return wartosc;
        }

        // Skladnik := Czynnik { ('*' | '/') Czynnik }
        static double Skladnik()
        {
            double wartosc = Czynnik();

            while (true)
            {
                PominSpacje();
                if (pozycja < tekstWejsciowy.Length && tekstWejsciowy[pozycja] == '*')
                {
                    pozycja++;
                    wartosc *= Czynnik();
                }
                else if (pozycja < tekstWejsciowy.Length && tekstWejsciowy[pozycja] == '/')
                {
                    pozycja++;
                    double dzielnik = Czynnik();
                    if (Math.Abs(dzielnik) == 0.0)
                    {
                        throw new DivideByZeroException("Próba dzielenia przez zero w wyrażeniu.");
                    }
                    wartosc /= dzielnik;
                }
                else
                {
                    break;
                }
            }

            return wartosc;
        }

        // Czynnik := ('+' | '-') Czynnik | '(' Wyrazenie ')' | Liczba
        static double Czynnik()
        {
            PominSpacje();
            if (pozycja >= tekstWejsciowy.Length)
            {
                throw new FormatException("Nieoczekiwany koniec wyrażenia.");
            }

            char aktualny = tekstWejsciowy[pozycja];

            if (aktualny == '+')
            {
                pozycja++;
                return Czynnik();
            }

            if (aktualny == '-')
            {
                pozycja++;
                return -Czynnik();
            }

            if (aktualny == '(')
            {
                pozycja++;
                double wartosc = Wyrazenie();
                PominSpacje();

                if (pozycja >= tekstWejsciowy.Length || tekstWejsciowy[pozycja] != ')')
                {
                    throw new FormatException("Brak zamykającego nawiasu ')'.");
                }

                pozycja++;
                return wartosc;
            }

            return WczytajLiczbe();
        }

        static double WczytajLiczbe()
        {
            PominSpacje();
            int start = pozycja;
            bool maSeparator = false;
            bool maCyfre = false;

            while (pozycja < tekstWejsciowy.Length)
            {
                char ch = tekstWejsciowy[pozycja];
                if (char.IsDigit(ch))
                {
                    maCyfre = true;
                    pozycja++;
                }
                else if ((ch == '.' || ch == ',') && !maSeparator)
                {
                    maSeparator = true;
                    pozycja++;
                }
                else
                {
                    break;
                }
            }

            if (!maCyfre)
            {
                throw new FormatException($"Oczekiwano liczby na pozycji {start + 1}.");
            }

            string fragment = tekstWejsciowy.Substring(start, pozycja - start).Replace(',', '.');
            if (!double.TryParse(fragment, NumberStyles.Float, CultureInfo.InvariantCulture, out double liczba))
            {
                throw new FormatException($"Niepoprawny format liczby \"{fragment}\".");
            }

            return liczba;
        }

        static void PominSpacje()
        {
            while (pozycja < tekstWejsciowy.Length && char.IsWhiteSpace(tekstWejsciowy[pozycja]))
            {
                pozycja++;
            }
        }
    }
}
