/*
 * Polecenie 3. Przeglądarka katalogów
 *
 * Napisz uproszczoną powłokę z poleceniami: dir – lista plików i podkatalogów bieżącego katalogu
 * z rozmiarami, cd nazwa / cd .. – zmiana katalogu, type plik – wyświetlenie pliku tekstowego,
 * find *.txt – wyszukanie plików według maski, exit.
 * Program działa w pętli, a błędy (nieistniejąca ścieżka, brak uprawnień) obsługuje wyjątkami,
 * wyświetlając komunikat i działając dalej (instrukcja 8, zadania 10–11).
 */

using System;
using System.IO;
using System.Text;

namespace Lab04
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            string biezacyKatalog = Directory.GetCurrentDirectory();

            Console.WriteLine("=== PRZEGLĄDARKA KATALOGÓW ===");
            WypiszPomoc();

            while (true)
            {
                Console.Write($"\n{biezacyKatalog}> ");
                string? wejscie = Console.ReadLine();
                if (wejscie is null)
                {
                    break;
                }

                string linia = wejscie.Trim();
                if (linia.Length == 0)
                {
                    continue;
                }

                int spacja = linia.IndexOf(' ');
                string polecenie = (spacja < 0 ? linia : linia.Substring(0, spacja)).ToLowerInvariant();
                string argument = spacja < 0 ? string.Empty : linia.Substring(spacja + 1).Trim();

                if (polecenie == "exit")
                {
                    break;
                }

                try
                {
                    switch (polecenie)
                    {
                        case "dir":
                            WykonajDir(biezacyKatalog);
                            break;

                        case "cd":
                            biezacyKatalog = WykonajCd(biezacyKatalog, argument);
                            break;

                        case "type":
                            WykonajType(biezacyKatalog, argument);
                            break;

                        case "find":
                            WykonajFind(biezacyKatalog, argument);
                            break;

                        case "help":
                            WypiszPomoc();
                            break;

                        default:
                            Console.WriteLine($"Nieznane polecenie: \"{polecenie}\". Wpisz 'help', aby zobaczyć listę poleceń.");
                            break;
                    }
                }
                catch (FileNotFoundException ex)
                {
                    Console.WriteLine($"Błąd: nie znaleziono pliku ({ex.Message}).");
                }
                catch (DirectoryNotFoundException ex)
                {
                    Console.WriteLine($"Błąd: nie znaleziono katalogu ({ex.Message}).");
                }
                catch (UnauthorizedAccessException ex)
                {
                    Console.WriteLine($"Błąd: brak uprawnień ({ex.Message}).");
                }
                catch (IOException ex)
                {
                    Console.WriteLine($"Błąd wejścia/wyjścia: {ex.Message}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Nieprawidłowy argument: {ex.Message}");
                }
            }

            Console.WriteLine("Zakończono działanie przeglądarki katalogów.");
        }

        private static void WypiszPomoc()
        {
            Console.WriteLine("Dostępne polecenia: dir, cd <nazwa>, cd .., type <plik>, find <maska>, help, exit");
        }

        private static void WykonajDir(string katalog)
        {
            DirectoryInfo infoKatalogu = new DirectoryInfo(katalog);
            DirectoryInfo[] podkatalogi = infoKatalogu.GetDirectories();
            FileInfo[] pliki = infoKatalogu.GetFiles();

            Console.WriteLine($"Zawartość katalogu: {katalog}");
            foreach (DirectoryInfo dir in podkatalogi)
            {
                Console.WriteLine($"  {"<DIR>",12}  {dir.Name}");
            }
            foreach (FileInfo plik in pliki)
            {
                Console.WriteLine($"  {plik.Length,10:N0} B  {plik.Name}");
            }

            Console.WriteLine($"Razem: {podkatalogi.Length} katalogów, {pliki.Length} plików.");
        }

        private static string WykonajCd(string biezacyKatalog, string argument)
        {
            if (string.IsNullOrWhiteSpace(argument))
            {
                Console.WriteLine(biezacyKatalog);
                return biezacyKatalog;
            }

            string docelowy = Path.GetFullPath(Path.Combine(biezacyKatalog, argument));
            if (!Directory.Exists(docelowy))
            {
                throw new DirectoryNotFoundException($"Ścieżka \"{docelowy}\" nie istnieje.");
            }

            // Próba odczytu wpisów w celu wczesnego wykrycia braku uprawnień
            _ = Directory.GetFileSystemEntries(docelowy);
            return docelowy;
        }

        private static void WykonajType(string biezacyKatalog, string nazwaPliku)
        {
            if (string.IsNullOrWhiteSpace(nazwaPliku))
            {
                throw new ArgumentException("Podaj nazwę pliku, np. type notatki.txt");
            }

            string sciezka = Path.GetFullPath(Path.Combine(biezacyKatalog, nazwaPliku));
            if (!File.Exists(sciezka))
            {
                throw new FileNotFoundException($"Plik \"{sciezka}\" nie istnieje.");
            }

            using (var sr = new StreamReader(sciezka, Encoding.UTF8))
            {
                string? linia;
                while ((linia = sr.ReadLine()) != null)
                {
                    Console.WriteLine(linia);
                }
            }
        }

        private static void WykonajFind(string biezacyKatalog, string maska)
        {
            string wzorzec = string.IsNullOrWhiteSpace(maska) ? "*" : maska;
            string[] dopasowania = Directory.GetFiles(biezacyKatalog, wzorzec);

            Console.WriteLine($"Wyszukiwanie \"{wzorzec}\" w {biezacyKatalog}: znaleziono {dopasowania.Length}");
            foreach (string sciezka in dopasowania)
            {
                var info = new FileInfo(sciezka);
                Console.WriteLine($"  {info.Length,10:N0} B  {info.Name}");
            }
        }
    }
}
