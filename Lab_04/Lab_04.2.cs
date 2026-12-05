/*
 * Polecenie 2. Statystyka danych z pliku
 *
 * Utwórz w Notatniku plik liczby.txt z kilkudziesięcioma liczbami rzeczywistymi (jedna w linii;
 * celowo dodaj kilka błędnych linii i pustych wierszy). Program pyta o nazwę pliku (jeśli użytkownik
 * nie poda rozszerzenia, dodaje .txt), odczytuje go strumieniem StreamReader i wyświetla:
 * liczbę poprawnych wartości, numery błędnych linii, minimum, maksimum, średnią i medianę.
 * Wyniki zapisuje do pliku liczby_wyniki.txt.
 * Program nie może zakończyć się błędem przy braku pliku ani przy błędnych danych.
 */

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Lab04
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.Write("Podaj nazwę pliku z liczbami (Enter = liczby.txt): ");
            string? nazwaWejsciowa = Console.ReadLine();
            if (nazwaWejsciowa is null)
            {
                return;
            }

            string nazwaPliku = string.IsNullOrWhiteSpace(nazwaWejsciowa)
                ? "liczby.txt"
                : nazwaWejsciowa.Trim();

            if (!Path.HasExtension(nazwaPliku))
            {
                nazwaPliku += ".txt";
            }

            // Bezpieczne odnalezienie pliku w bieżącym katalogu lub katalogu programu
            string sciezkaWejsciowa = nazwaPliku;
            if (!File.Exists(sciezkaWejsciowa))
            {
                string sciezkaWBazie = Path.Combine(AppContext.BaseDirectory, nazwaPliku);
                if (File.Exists(sciezkaWBazie))
                {
                    sciezkaWejsciowa = sciezkaWBazie;
                }
            }

            if (!File.Exists(sciezkaWejsciowa))
            {
                Console.WriteLine($"Nie znaleziono pliku \"{nazwaPliku}\".");
                Console.Write("Czy utworzyć przykładowy plik testowy z liczbami i błędnymi liniami? (t/n): ");
                string? odp = Console.ReadLine()?.Trim().ToLower();
                if (odp != "t" && odp != "tak")
                {
                    Console.WriteLine("Zakończono bez błędu.");
                    return;
                }

                if (!UtworzPrzykladowyPlik(sciezkaWejsciowa))
                {
                    return;
                }
                Console.WriteLine($"Utworzono przykładowy plik: {Path.GetFullPath(sciezkaWejsciowa)}");
            }

            List<double> wartosci = new List<double>();
            List<int> bledneLinie = new List<int>();
            List<int> pusteLinie = new List<int>();

            try
            {
                using (var sr = new StreamReader(sciezkaWejsciowa, Encoding.UTF8))
                {
                    string? linia;
                    int nrLinii = 0;

                    while ((linia = sr.ReadLine()) != null)
                    {
                        nrLinii++;

                        if (string.IsNullOrWhiteSpace(linia))
                        {
                            pusteLinie.Add(nrLinii);
                            continue;
                        }

                        string oczyszczona = linia.Trim();
                        if (double.TryParse(oczyszczona, NumberStyles.Float, CultureInfo.CurrentCulture, out double liczba) ||
                            double.TryParse(oczyszczona, NumberStyles.Float, CultureInfo.InvariantCulture, out liczba))
                        {
                            if (double.IsFinite(liczba))
                            {
                                wartosci.Add(liczba);
                            }
                            else
                            {
                                bledneLinie.Add(nrLinii);
                            }
                        }
                        else
                        {
                            bledneLinie.Add(nrLinii);
                        }
                    }
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Nie odnaleziono pliku \"{sciezkaWejsciowa}\".");
                return;
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Brak uprawnień do odczytu pliku: {ex.Message}");
                return;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Błąd wejścia/wyjścia podczas odczytu: {ex.Message}");
                return;
            }

            var raport = new StringBuilder();
            raport.AppendLine($"Analiza pliku: {Path.GetFileName(sciezkaWejsciowa)}");
            raport.AppendLine($"Liczba poprawnych wartości: {wartosci.Count}");
            raport.AppendLine($"Numery błędnych linii:      {(bledneLinie.Count > 0 ? string.Join(", ", bledneLinie) : "(brak)")}");
            raport.AppendLine($"Numery pustych linii:       {(pusteLinie.Count > 0 ? string.Join(", ", pusteLinie) : "(brak)")}");

            if (wartosci.Count > 0)
            {
                wartosci.Sort();
                double min = wartosci[0];
                double max = wartosci[^1];

                double suma = 0.0;
                foreach (double x in wartosci)
                {
                    suma += x;
                }
                double srednia = suma / wartosci.Count;

                int n = wartosci.Count;
                double mediana = n % 2 == 1
                    ? wartosci[n / 2]
                    : (wartosci[n / 2 - 1] + wartosci[n / 2]) / 2.0;

                raport.AppendLine($"Minimum:                    {min:F3}");
                raport.AppendLine($"Maksimum:                   {max:F3}");
                raport.AppendLine($"Średnia:                    {srednia:F3}");
                raport.AppendLine($"Mediana:                    {mediana:F3}");
            }
            else
            {
                raport.AppendLine("Brak poprawnych wartości liczbowych do obliczenia statystyk.");
            }

            Console.WriteLine();
            Console.Write(raport.ToString());

            // Zapis wyników do pliku <nazwa>_wyniki.txt
            string katalog = Path.GetDirectoryName(Path.GetFullPath(sciezkaWejsciowa)) ?? Directory.GetCurrentDirectory();
            string nazwaBazowa = Path.GetFileNameWithoutExtension(sciezkaWejsciowa);
            string sciezkaWynikow = Path.Combine(katalog, $"{nazwaBazowa}_wyniki.txt");

            try
            {
                File.WriteAllText(sciezkaWynikow, raport.ToString(), Encoding.UTF8);
                Console.WriteLine($"Zapisano wyniki do pliku: {sciezkaWynikow}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Brak uprawnień do zapisu wyników: {ex.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Błąd zapisu pliku wyników: {ex.Message}");
            }
        }

        private static bool UtworzPrzykladowyPlik(string sciezka)
        {
            string[] przyklad =
            {
                "12.5", "3,14", "", "abc", "-7.25", "100", "błąd_danych",
                "0", "45,8", "   ", "19.99", "23.4", "15,0", "xyz", "8.75"
            };

            try
            {
                File.WriteAllLines(sciezka, przyklad, Encoding.UTF8);
                return true;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Nie udało się utworzyć pliku testowego: {ex.Message}");
                return false;
            }
        }
    }
}
