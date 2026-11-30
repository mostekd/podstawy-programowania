/*
 * Polecenie 17. Szyfr Cezara – szyfrowanie i atak siłowy
 *
 * Wykorzystując listing 3.13, napisz program z menu: 1 – zaszyfruj, 2 – odszyfruj (znany klucz),
 * 3 – złam szyfr. Opcja 3 wyświetla wszystkie 25 możliwych odszyfrowań; rozszerz ją tak,
 * aby program sam wskazywał najbardziej prawdopodobny klucz – ten, dla którego w tekście jest
 * najwięcej częstych polskich liter (a, i, o, e, z, n).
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

            bool dziala = true;
            while (dziala)
            {
                Console.WriteLine();
                Console.WriteLine("=== SZYFR CEZARA ===");
                Console.WriteLine("1 – zaszyfruj tekst");
                Console.WriteLine("2 – odszyfruj tekst (znany klucz)");
                Console.WriteLine("3 – złam szyfr (atak siłowy + analiza częstości)");
                Console.WriteLine("0 – koniec");

                int wybor = WczytajInt("Wybór (0–3): ", 0, 3);
                if (wybor == -1) return;

                switch (wybor)
                {
                    case 1:
                        Console.Write("Podaj tekst do zaszyfrowania: ");
                        string? jawny = Console.ReadLine();
                        if (jawny is null) return;
                        int kluczSzyfr = WczytajInt("Podaj klucz przesunięcia: ");
                        Console.WriteLine($"Szyfrogram: {Cezar(jawny, kluczSzyfr)}");
                        break;

                    case 2:
                        Console.Write("Podaj szyfrogram: ");
                        string? szyfrogram = Console.ReadLine();
                        if (szyfrogram is null) return;
                        int kluczDeszyfr = WczytajInt("Podaj klucz użyty do szyfrowania: ");
                        Console.WriteLine($"Odszyfrowany tekst: {Cezar(szyfrogram, -kluczDeszyfr)}");
                        break;

                    case 3:
                        Console.Write("Podaj szyfrogram do złamania: ");
                        string? doZlamania = Console.ReadLine();
                        if (doZlamania is null) return;
                        ZlamSzyfr(doZlamania);
                        break;

                    case 0:
                        dziala = false;
                        break;
                }
            }

            Console.WriteLine("Do widzenia.");
        }

        // Listing 3.13: Szyfrowanie liter alfabetu łacińskiego o k pozycji
        static string Cezar(string tekst, int k)
        {
            k = ((k % 26) + 26) % 26;
            var sb = new StringBuilder(tekst.Length);

            foreach (char ch in tekst)
            {
                if (ch >= 'a' && ch <= 'z')
                {
                    sb.Append((char)('a' + (ch - 'a' + k) % 26));
                }
                else if (ch >= 'A' && ch <= 'Z')
                {
                    sb.Append((char)('A' + (ch - 'A' + k) % 26));
                }
                else
                {
                    sb.Append(ch);
                }
            }

            return sb.ToString();
        }

        static void ZlamSzyfr(string szyfrogram)
        {
            const string CzestePolskieLitery = "aioezn";

            int najlepszyKlucz = 1;
            int maxPunktow = -1;
            string najlepszeOdszyfrowanie = szyfrogram;

            Console.WriteLine();
            Console.WriteLine("Wszystkie 25 możliwych odszyfrowań:");

            for (int k = 1; k <= 25; k++)
            {
                string kandydat = Cezar(szyfrogram, -k);
                int punkty = PoliczCzesteLitery(kandydat, CzestePolskieLitery);

                Console.WriteLine($"  k = {k,2} [trafień={punkty,2}]: {kandydat}");

                if (punkty > maxPunktow)
                {
                    maxPunktow = punkty;
                    najlepszyKlucz = k;
                    najlepszeOdszyfrowanie = kandydat;
                }
            }

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Najbardziej prawdopodobny klucz: k = {najlepszyKlucz} (liczba liter a,i,o,e,z,n: {maxPunktow})");
            Console.WriteLine($"Prawdopodobny tekst jawny: {najlepszeOdszyfrowanie}");
            Console.ResetColor();
        }

        static int PoliczCzesteLitery(string tekst, string szukaneLitery)
        {
            int licznik = 0;
            foreach (char ch in tekst)
            {
                char mala = char.ToLowerInvariant(ch);
                if (szukaneLitery.Contains(mala))
                {
                    licznik++;
                }
            }
            return licznik;
        }

        static int WczytajInt(string komunikat, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                Console.Write(komunikat);
                string? wejscie = Console.ReadLine();
                if (wejscie is null) return -1;

                if (int.TryParse(wejscie, out int wynik) && wynik >= min && wynik <= max)
                {
                    return wynik;
                }

                Console.WriteLine($"Błąd! Podaj liczbę całkowitą z zakresu {min}..{max}.");
            }
        }
    }
}
