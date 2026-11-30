/*
 * Polecenie 19. Walidator hasła i numeru PESEL
 *
 * Napisz metodę List<string> SprawdzHaslo(string haslo) zwracającą listę niespełnionych wymagań:
 * co najmniej 12 znaków, mała i wielka litera, cyfra, znak specjalny, brak trzech identycznych
 * znaków z rzędu. Napisz też metodę bool CzyPoprawnyPesel(string pesel), która sprawdza długość,
 * cyfry i cyfrę kontrolną (wagi 1-3-7-9-1-3-7-9-1-3) oraz metodę odczytującą z numeru PESEL
 * datę urodzenia i płeć.
 */

using System;
using System.Collections.Generic;
using System.Text;

namespace Lab03
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // --- Testy walidatora hasła ---
            Console.WriteLine("=== Testy walidatora hasła ===");
            string[] przykladoweHasla = { "abc", "BardzoSilneHaslo123!", "HasloZZZ12345!" };

            foreach (string haslo in przykladoweHasla)
            {
                List<string> bledy = SprawdzHaslo(haslo);
                Console.WriteLine($"Hasło \"{haslo}\": " +
                    (bledy.Count == 0 ? "POPRAWNE" : "NIESPEŁNIONE -> " + string.Join("; ", bledy)));
            }

            // --- Testy walidatora numeru PESEL ---
            Console.WriteLine();
            Console.WriteLine("=== Testy walidatora numeru PESEL ===");
            string[] przykladowePesele = { "02270803624", "90010112356", "90010112350", "90023012345", "12345" };

            foreach (string pesel in przykladowePesele)
            {
                if (CzyPoprawnyPesel(pesel))
                {
                    var (dataUrodzenia, plec) = OdczytajDaneZPeselu(pesel);
                    Console.WriteLine($"PESEL {pesel}: POPRAWNY | Data ur.: {dataUrodzenia:yyyy-MM-dd}, Płeć: {plec}");
                }
                else
                {
                    Console.WriteLine($"PESEL {pesel}: NIEPOPRAWNY");
                }
            }

            // --- Weryfikacja interaktywna ---
            Console.WriteLine();
            Console.Write("Wpisz własne hasło do sprawdzenia (lub Enter, aby pominąć): ");
            string? wlasneHaslo = Console.ReadLine();
            if (!string.IsNullOrEmpty(wlasneHaslo))
            {
                List<string> uwagi = SprawdzHaslo(wlasneHaslo);
                Console.WriteLine(uwagi.Count == 0
                    ? "Hasło spełnia wszystkie wymagania."
                    : "Brakujące wymagania: " + string.Join("; ", uwagi));
            }

            Console.Write("Wpisz własny numer PESEL do sprawdzenia (lub Enter, aby pominąć): ");
            string? wlasnyPesel = Console.ReadLine();
            if (!string.IsNullOrEmpty(wlasnyPesel))
            {
                if (CzyPoprawnyPesel(wlasnyPesel))
                {
                    var (data, plec) = OdczytajDaneZPeselu(wlasnyPesel);
                    Console.WriteLine($"PESEL poprawny. Data urodzenia: {data:yyyy-MM-dd}, Płeć: {plec}");
                }
                else
                {
                    Console.WriteLine("Podany numer PESEL jest niepoprawny.");
                }
            }
        }

        static List<string> SprawdzHaslo(string haslo)
        {
            var bledy = new List<string>();
            if (haslo is null)
            {
                bledy.Add("hasło nie może być puste");
                return bledy;
            }

            if (haslo.Length < 12)
            {
                bledy.Add("co najmniej 12 znaków");
            }

            bool maMala = false;
            bool maWielka = false;
            bool maCyfre = false;
            bool maSpecjalny = false;
            bool trzyIdentyczne = false;

            for (int i = 0; i < haslo.Length; i++)
            {
                char ch = haslo[i];
                if (char.IsLower(ch)) maMala = true;
                else if (char.IsUpper(ch)) maWielka = true;
                else if (char.IsDigit(ch)) maCyfre = true;
                else if (!char.IsWhiteSpace(ch)) maSpecjalny = true;

                if (i >= 2 && haslo[i] == haslo[i - 1] && haslo[i] == haslo[i - 2])
                {
                    trzyIdentyczne = true;
                }
            }

            if (!maMala) bledy.Add("brak małej litery");
            if (!maWielka) bledy.Add("brak wielkiej litery");
            if (!maCyfre) bledy.Add("brak cyfry");
            if (!maSpecjalny) bledy.Add("brak znaku specjalnego");
            if (trzyIdentyczne) bledy.Add("zawiera trzy identyczne znaki z rzędu");

            return bledy;
        }

        static bool CzyPoprawnyPesel(string pesel)
        {
            if (string.IsNullOrEmpty(pesel) || pesel.Length != 11)
            {
                return false;
            }

            for (int i = 0; i < 11; i++)
            {
                if (pesel[i] < '0' || pesel[i] > '9')
                {
                    return false;
                }
            }

            // Sprawdzenie cyfry kontrolnej (wagi 1-3-7-9-1-3-7-9-1-3)
            int[] wagi = { 1, 3, 7, 9, 1, 3, 7, 9, 1, 3 };
            int suma = 0;
            for (int i = 0; i < 10; i++)
            {
                suma += (pesel[i] - '0') * wagi[i];
            }

            int cyfraKontrolna = (10 - (suma % 10)) % 10;
            if (cyfraKontrolna != (pesel[10] - '0'))
            {
                return false;
            }

            // Sprawdzenie poprawności zakodowanej daty urodzenia
            return TryOdczytajDateZPeselu(pesel, out _);
        }

        static (DateTime DataUrodzenia, string Plec) OdczytajDaneZPeselu(string pesel)
        {
            if (!CzyPoprawnyPesel(pesel) || !TryOdczytajDateZPeselu(pesel, out DateTime data))
            {
                throw new ArgumentException("Podany numer PESEL jest niepoprawny.", nameof(pesel));
            }

            int cyfraPlci = pesel[9] - '0';
            string plec = cyfraPlci % 2 == 0 ? "Kobieta" : "Mężczyzna";

            return (data, plec);
        }

        private static bool TryOdczytajDateZPeselu(string pesel, out DateTime dataUrodzenia)
        {
            dataUrodzenia = default;

            int rok2 = (pesel[0] - '0') * 10 + (pesel[1] - '0');
            int miesiacKod = (pesel[2] - '0') * 10 + (pesel[3] - '0');
            int dzien = (pesel[4] - '0') * 10 + (pesel[5] - '0');

            int stulecie;
            int miesiac;

            if (miesiacKod >= 1 && miesiacKod <= 12)
            {
                stulecie = 1900;
                miesiac = miesiacKod;
            }
            else if (miesiacKod >= 21 && miesiacKod <= 32)
            {
                stulecie = 2000;
                miesiac = miesiacKod - 20;
            }
            else if (miesiacKod >= 41 && miesiacKod <= 52)
            {
                stulecie = 2100;
                miesiac = miesiacKod - 40;
            }
            else if (miesiacKod >= 61 && miesiacKod <= 72)
            {
                stulecie = 2200;
                miesiac = miesiacKod - 60;
            }
            else if (miesiacKod >= 81 && miesiacKod <= 92)
            {
                stulecie = 1800;
                miesiac = miesiacKod - 80;
            }
            else
            {
                return false;
            }

            int pelnyRok = stulecie + rok2;
            if (dzien < 1 || dzien > DateTime.DaysInMonth(pelnyRok, miesiac))
            {
                return false;
            }

            dataUrodzenia = new DateTime(pelnyRok, miesiac, dzien);
            return true;
        }
    }
}
