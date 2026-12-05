/*
 * Polecenie 13. Uruchomienie i analiza aplikacji zintegrowanej
 *
 * Uruchom program z listingu 4.8. Dodaj kilku studentów i oceny, zamknij program i uruchom
 * ponownie – sprawdź, czy dane zostały wczytane. Otwórz plik studenci.csv w Notatniku.
 * Następnie wskaż w kodzie:
 * (a) miejsca obsługi wyjątków,
 * (b) użycie LINQ,
 * (c) zastosowanie enkapsulacji,
 * (d) metodę, którą warto byłoby podzielić na mniejsze.
 */

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Lab04
{
    // ======== WARSTWA MODELU – dane i reguły dziedzinowe ========
    class Student
    {
        public int NrAlbumu { get; }
        public string Imie { get; }
        public string Nazwisko { get; }
        public List<double> Oceny { get; } = new List<double>();
        // (b) LINQ: Average() na liście ocen
        public double Srednia => Oceny.Count == 0 ? 0 : Oceny.Average();

        // (c) Enkapsulacja: właściwości tylko do odczytu (get) + walidacja niezmienników w konstruktorze
        public Student(int nrAlbumu, string imie, string nazwisko)
        {
            if (nrAlbumu <= 0) throw new ArgumentOutOfRangeException(nameof(nrAlbumu));
            if (string.IsNullOrWhiteSpace(nazwisko)) throw new ArgumentException("Puste nazwisko.");
            NrAlbumu = nrAlbumu;
            Imie = (imie ?? string.Empty).Trim();
            Nazwisko = nazwisko.Trim();
        }

        public override string ToString() =>
            $"{NrAlbumu,-8}{Nazwisko,-16}{Imie,-12}{string.Join(" ", Oceny),-20}{Srednia,6:F2}";
    }

    // ======== WARSTWA DOSTĘPU DO DANYCH – zapis i odczyt pliku ========
    class RepozytoriumStudentow
    {
        // (c) Enkapsulacja: prywatne pole ze ścieżką do pliku i prywatna kultura niezmienna
        private readonly string plik;
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public RepozytoriumStudentow(string plik) { this.plik = plik; }

        public List<Student> Wczytaj()
        {
            var lista = new List<Student>();
            if (!File.Exists(plik)) return lista;

            foreach (string linia in File.ReadAllLines(plik, Encoding.UTF8))
            {
                string[] p = linia.Split(';');
                if (p.Length < 3 || !int.TryParse(p[0], out int nr)) continue;

                var s = new Student(nr, p[1], p[2]);
                if (p.Length > 3 && p[3].Length > 0)
                {
                    foreach (string o in p[3].Split(','))
                    {
                        if (double.TryParse(o, NumberStyles.Float, Inv, out double ocena))
                        {
                            s.Oceny.Add(ocena);
                        }
                    }
                }
                lista.Add(s);
            }
            return lista;
        }

        public void Zapisz(List<Student> lista)
        {
            // (b) LINQ: Select do projekcji obiektów Student na wiersze CSV
            var linie = lista.Select(s =>
                $"{s.NrAlbumu};{s.Imie};{s.Nazwisko};" +
                string.Join(",", s.Oceny.Select(o => o.ToString(Inv))));
            File.WriteAllLines(plik, linie, Encoding.UTF8);
        }
    }

    // ======== WARSTWA INTERFEJSU UŻYTKOWNIKA ========
    class Program
    {
        private static List<Student> studenci = new List<Student>();
        private static RepozytoriumStudentow repo = new RepozytoriumStudentow(
            Path.Combine(AppContext.BaseDirectory, "studenci.csv"));

        /*
         * Analiza kodu (Polecenie 13):
         * (a) Miejsca obsługi wyjątków:
         *     - blok try/catch (Exception) w Main przy wczytywaniu pliku CSV,
         *     - blok try/catch (ArgumentException) w DodajStudenta() przy tworzeniu obiektu Student,
         *     - rzucanie wyjątków w konstruktorze Student (ArgumentOutOfRangeException, ArgumentException).
         * (b) Użycie LINQ:
         *     - Student.Srednia: Oceny.Average()
         *     - RepozytoriumStudentow.Zapisz: lista.Select(...) oraz s.Oceny.Select(...)
         *     - Lista(): lista.OrderBy(...)
         *     - Znajdz(): studenci.FirstOrDefault(...)
         *     - DodajOcene(): skala.Contains(...)
         *     - Szukaj(): studenci.Where(...)
         *     - Raport(): studenci.OrderByDescending(...), studenci.Average(...)
         * (c) Zastosowanie enkapsulacji:
         *     - prywatne pola plik/Inv w RepozytoriumStudentow,
         *     - właściwości tylko do odczytu (NrAlbumu, Imie, Nazwisko) i walidacja w konstruktorze Student.
         *     (Uwaga: właściwość Oceny w tej bazowej wersji wystawia bezpośrednio List<double>,
         *      co w poleceniu 14 warto zastąpić metodą DodajOcene i IReadOnlyList<double>).
         * (d) Metoda, którą warto podzielić na mniejsze:
         *     - Main() łączy wczytanie danych, pętlę menu oraz zapis – warto wydzielić m.in. WyswietlMenu().
         */
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            string plik = Path.Combine(AppContext.BaseDirectory, "studenci.csv");
            repo = new RepozytoriumStudentow(plik);

            // (a) Obsługa wyjątku odczytu danych przy starcie
            try
            {
                studenci = repo.Wczytaj();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Nie udało się wczytać danych ({ex.Message}).");
                studenci = new List<Student>();
            }

            bool dziala = true;
            while (dziala)
            {
                Console.WriteLine("\n=== DZIENNIK OCEN === (studentów: " + studenci.Count + ")");
                Console.WriteLine("1 Lista  2 Dodaj studenta  3 Dodaj ocenę  4 Usuń");
                Console.WriteLine("5 Szukaj 6 Raport          0 Zapisz i wyjdź");
                Console.Write("> ");

                string? wybor = Console.ReadLine();
                if (wybor is null)
                {
                    break;
                }

                switch (wybor)
                {
                    case "1": Lista(studenci); break;
                    case "2": DodajStudenta(); break;
                    case "3": DodajOcene(); break;
                    case "4": Usun(); break;
                    case "5": Szukaj(); break;
                    case "6": Raport(); break;
                    case "0": dziala = false; break;
                    default: Console.WriteLine("Nieznana opcja."); break;
                }
            }

            repo.Zapisz(studenci);
            Console.WriteLine($"Zapisano dane do {plik}");
        }

        private static void Lista(IEnumerable<Student> lista)
        {
            Console.WriteLine($"{"Album",-8}{"Nazwisko",-16}{"Imię",-12}{"Oceny",-20}{"Śr.",6}");
            Console.WriteLine(new string('-', 62));
            foreach (Student s in lista.OrderBy(s => s.Nazwisko))
            {
                Console.WriteLine(s);
            }
        }

        private static Student? Znajdz(int nr) => studenci.FirstOrDefault(s => s.NrAlbumu == nr);

        private static void DodajStudenta()
        {
            int nr = WczytajInt("Nr albumu: ");
            if (Znajdz(nr) != null)
            {
                Console.WriteLine("Taki numer już istnieje.");
                return;
            }

            Console.Write("Imię: ");
            string imie = Console.ReadLine() ?? string.Empty;
            Console.Write("Nazwisko: ");
            string nazw = Console.ReadLine() ?? string.Empty;

            // (a) Obsługa wyjątku walidacji danych studenta
            try
            {
                studenci.Add(new Student(nr, imie, nazw));
                Console.WriteLine("Dodano.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Błąd danych: {ex.Message}");
            }
        }

        private static void DodajOcene()
        {
            Student? s = Znajdz(WczytajInt("Nr albumu: "));
            if (s == null)
            {
                Console.WriteLine("Brak studenta.");
                return;
            }

            Console.Write("Ocena (2–5, np. 4,5): ");
            double[] skala = { 2, 3, 3.5, 4, 4.5, 5 };
            if (double.TryParse(Console.ReadLine(), out double o) && skala.Contains(o))
            {
                s.Oceny.Add(o);
                Console.WriteLine("Dodano ocenę.");
            }
            else
            {
                Console.WriteLine("Niedozwolona ocena.");
            }
        }

        private static void Usun()
        {
            Student? s = Znajdz(WczytajInt("Nr albumu: "));
            if (s != null && studenci.Remove(s))
            {
                Console.WriteLine("Usunięto.");
            }
            else
            {
                Console.WriteLine("Brak studenta.");
            }
        }

        private static void Szukaj()
        {
            Console.Write("Fragment nazwiska: ");
            string f = Console.ReadLine() ?? string.Empty;
            Lista(studenci.Where(s => s.Nazwisko.Contains(f, StringComparison.OrdinalIgnoreCase)));
        }

        private static void Raport()
        {
            string nazwa = $"raport_{DateTime.Now:yyyyMMdd_HHmm}.txt";
            string plik = Path.Combine(AppContext.BaseDirectory, nazwa);

            using (var sw = new StreamWriter(plik, false, Encoding.UTF8))
            {
                sw.WriteLine($"Raport z dnia {DateTime.Now:dd.MM.yyyy HH:mm}");
                foreach (Student s in studenci.OrderByDescending(s => s.Srednia))
                {
                    sw.WriteLine(s);
                }
                if (studenci.Count > 0)
                {
                    sw.WriteLine($"Średnia grupy: {studenci.Average(s => s.Srednia):F2}");
                }
            }

            Console.WriteLine($"Raport zapisano: {plik}");
        }

        private static int WczytajInt(string komunikat)
        {
            int w;
            Console.Write(komunikat);
            while (true)
            {
                string? tekst = Console.ReadLine();
                if (tekst is null) return 0;
                if (int.TryParse(tekst, out w)) return w;
                Console.Write("Podaj liczbę całkowitą: ");
            }
        }
    }
}
