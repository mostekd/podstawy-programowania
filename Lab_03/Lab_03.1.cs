/*
 * Polecenie 1. Biblioteka funkcji matematycznych
 *
 * W klasie Program zdefiniuj metody statyczne: bool CzyPierwsza(int n), int Nwd(int a, int b)
 * (iteracyjnie), int Nww(int a, int b) (z wykorzystaniem Nwd), long Silnia(int n) (iteracyjnie),
 * int OdwrocCyfry(int n) (np. 1234 -> 4321) oraz bool CzyPalindromLiczbowy(int n)
 * (wykorzystaj OdwrocCyfry).
 * W Main przetestuj każdą metodę dla kilku wartości, w tym przypadków brzegowych (0, 1, liczby ujemne).
 * Dla każdej metody napisz komentarz dokumentacyjny /// (szablon <summary>).
 */

using System;
using System.Text;

namespace Lab03
{
    class Program
    {
        /// <summary>
        /// Sprawdza, czy podana liczba całkowita jest liczbą pierwszą.
        /// </summary>
        /// <param name="n">Badana liczba całkowita.</param>
        /// <returns>True, jeśli liczba jest pierwsza; w przeciwnym razie false.</returns>
        static bool CzyPierwsza(int n)
        {
            if (n < 2) return false;
            if (n == 2) return true;
            if (n % 2 == 0) return false;

            for (int d = 3; (long)d * d <= n; d += 2)
            {
                if (n % d == 0) return false;
            }
            return true;
        }

        /// <summary>
        /// Oblicza iteracyjnie największy wspólny dzielnik (NWD) dwóch liczb całkowitych algorytmem Euklidesa.
        /// </summary>
        /// <param name="a">Pierwsza liczba całkowita.</param>
        /// <param name="b">Druga liczba całkowita.</param>
        /// <returns>Nieujemny największy wspólny dzielnik liczb a i b.</returns>
        static int Nwd(int a, int b)
        {
            long la = Math.Abs((long)a);
            long lb = Math.Abs((long)b);

            while (lb != 0)
            {
                long reszta = la % lb;
                la = lb;
                lb = reszta;
            }

            return (int)la;
        }

        /// <summary>
        /// Oblicza najmniejszą wspólną wielokrotność (NWW) dwóch liczb całkowitych z wykorzystaniem Nwd.
        /// </summary>
        /// <param name="a">Pierwsza liczba całkowita.</param>
        /// <param name="b">Druga liczba całkowita.</param>
        /// <returns>Najmniejsza wspólna wielokrotność liczb a i b (0, jeśli którakolwiek wynosi 0).</returns>
        static int Nww(int a, int b)
        {
            if (a == 0 || b == 0) return 0;

            int dzielnik = Nwd(a, b);
            long wynik = Math.Abs((long)a / dzielnik * b);
            return (int)wynik;
        }

        /// <summary>
        /// Oblicza iteracyjnie silnię liczby całkowitej n (n!).
        /// </summary>
        /// <param name="n">Liczba całkowita z zakresu 0..20.</param>
        /// <returns>Wartość n! jako liczba typu long.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Gdy n jest ujemne lub większe od 20.</exception>
        static long Silnia(int n)
        {
            if (n < 0 || n > 20)
            {
                throw new ArgumentOutOfRangeException(nameof(n), "Silnia w typie long jest zdefiniowana dla n z zakresu 0..20.");
            }

            long wynik = 1;
            for (int i = 2; i <= n; i++)
            {
                wynik *= i;
            }
            return wynik;
        }

        /// <summary>
        /// Odwraca kolejność cyfr liczby całkowitej (zachowując znak dla liczb ujemnych).
        /// </summary>
        /// <param name="n">Liczba wejściowa.</param>
        /// <returns>Liczba o odwróconej kolejności cyfr.</returns>
        static int OdwrocCyfry(int n)
        {
            int znak = n < 0 ? -1 : 1;
            long wartosc = Math.Abs((long)n);
            long odwrocona = 0;

            while (wartosc > 0)
            {
                odwrocona = odwrocona * 10 + (wartosc % 10);
                wartosc /= 10;
            }

            return (int)(znak * odwrocona);
        }

        /// <summary>
        /// Sprawdza, czy nieujemna liczba całkowita jest palindromem liczbowym.
        /// </summary>
        /// <param name="n">Badana liczba całkowita.</param>
        /// <returns>True dla palindromu nieujemnego; w przeciwnym razie false.</returns>
        static bool CzyPalindromLiczbowy(int n)
        {
            if (n < 0) return false;
            return n == OdwrocCyfry(n);
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("=== Test: CzyPierwsza ===");
            foreach (int n in new[] { -5, 0, 1, 2, 3, 4, 17, 25, 97 })
            {
                Console.WriteLine($"CzyPierwsza({n,3}) = {CzyPierwsza(n)}");
            }

            Console.WriteLine();
            Console.WriteLine("=== Test: Nwd i Nww ===");
            foreach (var (a, b) in new[] { (48, 18), (0, 5), (0, 0), (-12, 8), (17, 13) })
            {
                Console.WriteLine($"Nwd({a,3}, {b,2}) = {Nwd(a, b),2}, Nww({a,3}, {b,2}) = {Nww(a, b)}");
            }

            Console.WriteLine();
            Console.WriteLine("=== Test: Silnia ===");
            foreach (int n in new[] { -2, 0, 1, 5, 10, 20 })
            {
                try
                {
                    Console.WriteLine($"Silnia({n,2}) = {Silnia(n)}");
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine($"Silnia({n,2}) -> wyjątek: {ex.Message}");
                }
            }

            Console.WriteLine();
            Console.WriteLine("=== Test: OdwrocCyfry i CzyPalindromLiczbowy ===");
            foreach (int n in new[] { 0, 1, 1234, 1221, 12321, 1200, -121 })
            {
                Console.WriteLine($"n = {n,6} -> OdwrocCyfry = {OdwrocCyfry(n),6}, CzyPalindrom = {CzyPalindromLiczbowy(n)}");
            }
        }
    }
}
