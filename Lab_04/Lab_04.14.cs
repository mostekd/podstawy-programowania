/*
 * Polecenie 14. Rozbudowa Dziennika ocen
 *
 * Przenieś klasy Student i RepozytoriumStudentow do osobnych plików. Zastąp proste menu metodami
 * z listingu 4.7 (nagłówek, kolory, potwierdzenia). Dodaj funkcje: edycja danych studenta,
 * usunięcie oceny, potwierdzenie przed usunięciem studenta, statystyka grupy (rozkład ocen
 * – histogram z ćwiczenia 2), eksport listy studentów zagrożonych (średnia < 3,0) do osobnego pliku.
 *
 * UWAGA STRUKTURALNA:
 * Aby plik Lab_04.14.cs pozostał samodzielnym, bezpośrednio kompilowalnym programem zgodnie z wymogiem
 * zadania, wszystkie trzy warstwy (odpowiadające plikom Student.cs, RepozytoriumStudentow.cs oraz
 * Program.cs w wieloplikowym projekcie Visual Studio) umieszczono w osobnych, wyraźnie wydzielonych sekcjach.
 */

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Lab04
{
    // =========================================================================
    // SEKCJA 1 (docelowo plik: Student.cs) – WARSTWA MODELU
    // =========================================================================
    class Student
    {
        public static readonly double[] DozwolonaSkalaOcen = { 2.0, 3.0, 3.5, 4.0, 4.5, 5.0 };

        private string imie = string.Empty;
        private string nazwisko = string.Empty;
        private readonly List<double> oceny = new List<double>();

        public int NrAlbumu { get; }

        public string Imie
        {
            get { return imie; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Imię nie może być puste.");
                }
                imie = value.Trim();
            }
        }

        public string Nazwisko
        {
            get { return nazwisko; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Nazwisko nie może być puste.");
                }
                nazwisko = value.Trim();
            }
        }

        public IReadOnlyList<double> Oceny => oceny;
        public double Srednia => oceny.Count == 0 ? 0.0 : oceny.Average();

        public Student(int nrAlbumu, string imie, string nazwisko)
        {
            if (nrAlbumu <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(nrAlbumu), "Numer albumu musi być dodatni.");
            }

            NrAlbumu = nrAlbumu;
            Imie = imie;
            Nazwisko = nazwisko;
        }

        public void DodajOcene(double ocena)
        {
            if (Array.IndexOf(DozwolonaSkalaOcen, ocena) < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(ocena), "Niedozwolona ocena (skala: 2; 3; 3,5; 4; 4,5; 5).");
            }
            oceny.Add(ocena);
        }

        public bool UsunOceneNaPozycji(int indeks)
        {
            if (indeks < 0 || indeks >= oceny.Count)
            {
                return false;
            }
            oceny.RemoveAt(indeks);
            return true;
        }

        public override string ToString() =>
            $"{NrAlbumu,-8}{Nazwisko,-16}{Imie,-12}{string.Join(" ", oceny),-22}{Srednia,6:F2}";
    }

    // =========================================================================
    // SEKCJA 2 (docelowo plik: RepozytoriumStudentow.cs) – WARSTWA DOSTĘPU DO DANYCH
    // =========================================================================
    class RepozytoriumStudentow
    {
        private readonly string sciezkaPliku;
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public RepozytoriumStudentow(string sciezkaPliku)
        {
            this.sciezkaPliku = sciezkaPliku;
        }

        public List<Student> Wczytaj()
        {
            var lista = new List<Student>();
            if (!File.Exists(sciezkaPliku))
            {
                return lista;
            }

            foreach (string linia in File.ReadAllLines(sciezkaPliku, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(linia)) continue;

                string[] p = linia.Split(';');
                if (p.Length < 3 || !int.TryParse(p[0], NumberStyles.Integer, Inv, out int nr))
                {
                    continue;
                }

                try
                {
                    var s = new Student(nr, p[1], p[2]);
                    if (p.Length > 3 && !string.IsNullOrWhiteSpace(p[3]))
                    {
                        foreach (string ocenaTekst in p[3].Split(',', StringSplitOptions.RemoveEmptyEntries))
                        {
                            if (double.TryParse(ocenaTekst, NumberStyles.Float, Inv, out double ocena))
                            {
                                s.DodajOcene(ocena);
                            }
                        }
                    }
                    lista.Add(s);
                }
                catch (ArgumentException)
                {
                    // Pominięcie uszkodzonej linii w pliku
                }
            }

            return lista;
        }

        public void Zapisz(IEnumerable<Student> lista)
        {
            var linie = lista.Select(s =>
                $"{s.NrAlbumu};{s.Imie};{s.Nazwisko};" +
                string.Join(",", s.Oceny.Select(o => o.ToString(Inv))));
            File.WriteAllLines(sciezkaPliku, linie, Encoding.UTF8);
        }

        public void EksportujZagrozonych(string sciezkaEksportu, IEnumerable<Student> zagrozeni)
        {
            using (var sw = new StreamWriter(sciezkaEksportu, false, Encoding.UTF8))
            {
                sw.WriteLine($"Lista studentów zagrożonych (średnia < 3,0) – stan na {DateTime.Now:yyyy-MM-dd HH:mm}");
                sw.WriteLine(new string('-', 64));
                foreach (Student s in zagrozeni)
                {
                    sw.WriteLine(s);
                }
            }
        }
    }

    // =========================================================================
    // SEKCJA 3 (docelowo plik: Program.cs) – WARSTWA INTERFEJSU UŻYTKOWNIKA
    // =========================================================================
    class Program
    {
        private static List<Student> studenci = new List<Student>();
        private static readonly string PlikDanych = Path.Combine(AppContext.BaseDirectory, "studenci_rozbudowany.csv");
        private static readonly RepozytoriumStudentow Repo = new RepozytoriumStudentow(PlikDanych);

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            try
            {
                studenci = Repo.Wczytaj();
            }
            catch (Exception ex)
            {
                Komunikat($"Nie udało się wczytać danych ({ex.Message}). Rozpoczęto z pustą listą.", true);
                studenci = new List<Student>();
                Pauza();
            }

            bool dziala = true;
            while (dziala)
            {
                int wybor = Menu(
                    $"Dziennik ocen (studentów: {studenci.Count})",
                    "Lista studentów",
                    "Dodaj studenta",
                    "Edytuj dane studenta",
                    "Dodaj ocenę",
                    "Usuń ocenę",
                    "Usuń studenta",
                    "Szukaj studenta",
                    "Statystyka grupy i histogram ocen",
                    "Eksport studentów zagrożonych (średnia < 3,0)"
                );

                switch (wybor)
                {
                    case 1: WyswietlListe(studenci); Pauza(); break;
                    case 2: DodajStudenta(); Pauza(); break;
                    case 3: EdytujStudenta(); Pauza(); break;
                    case 4: DodajOcene(); Pauza(); break;
                    case 5: UsunOcene(); Pauza(); break;
                    case 6: UsunStudenta(); Pauza(); break;
                    case 7: SzukajStudenta(); Pauza(); break;
                    case 8: WyswietlStatystykeGrupy(); Pauza(); break;
                    case 9: EksportujZagrozonych(); Pauza(); break;
                    case 0: dziala = false; break;
                }
            }

            try
            {
                Repo.Zapisz(studenci);
                Komunikat($"Zapisano dane do: {PlikDanych}");
            }
            catch (IOException ex)
            {
                Komunikat($"Błąd zapisu danych: {ex.Message}", true);
            }
        }

        // --- Metody pomocnicze CLI (na podstawie Listingu 4.7) ---
        private static void Naglowek(string tytul)
        {
            if (!Console.IsOutputRedirected)
            {
                Console.Clear();
            }
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(new string('═', 56));
            Console.WriteLine($"  {tytul.ToUpper()}");
            Console.WriteLine(new string('═', 56));
            Console.ResetColor();
        }

        private static void Komunikat(string tekst, bool blad = false)
        {
            Console.ForegroundColor = blad ? ConsoleColor.Red : ConsoleColor.Green;
            Console.WriteLine(tekst);
            Console.ResetColor();
        }

        private static bool Potwierdz(string pytanie)
        {
            Console.Write($"{pytanie} (t/n): ");
            if (!Console.IsInputRedirected)
            {
                ConsoleKey key = Console.ReadKey(true).Key;
                Console.WriteLine(key == ConsoleKey.T ? "t" : "n");
                return key == ConsoleKey.T;
            }

            string? odp = Console.ReadLine()?.Trim().ToLowerInvariant();
            return odp == "t" || odp == "tak";
        }

        private static void Pauza()
        {
            if (Console.IsInputRedirected) return;
            Console.WriteLine();
            Console.Write("Naciśnij dowolny klawisz...");
            Console.ReadKey(true);
        }

        private static int Menu(string tytul, params string[] opcje)
        {
            Naglowek(tytul);
            for (int i = 0; i < opcje.Length; i++)
            {
                Console.WriteLine($"  [{i + 1}] {opcje[i]}");
            }
            Console.WriteLine("  [0] Zapisz i wyjdź");

            while (true)
            {
                Console.Write("\nWybierz opcję: ");
                string? wejscie = Console.ReadLine();
                if (wejscie is null) return 0;

                if (int.TryParse(wejscie, out int w) && w >= 0 && w <= opcje.Length)
                {
                    return w;
                }
                Komunikat("Nieprawidłowy wybór.", true);
            }
        }

        // --- Operacje na studentach i ocenach ---
        private static Student? ZnajdzStudenta(int nrAlbumu) =>
            studenci.FirstOrDefault(s => s.NrAlbumu == nrAlbumu);

        private static void WyswietlListe(IEnumerable<Student> lista)
        {
            Naglowek("Lista studentów");
            var posortowana = lista.OrderBy(s => s.Nazwisko).ThenBy(s => s.Imie).ToList();
            if (posortowana.Count == 0)
            {
                Console.WriteLine("Brak studentów do wyświetlenia.");
                return;
            }

            Console.WriteLine($"{"Album",-8}{"Nazwisko",-16}{"Imię",-12}{"Oceny",-22}{"Śr.",6}");
            Console.WriteLine(new string('-', 64));
            foreach (Student s in posortowana)
            {
                Console.WriteLine(s);
            }
        }

        private static void DodajStudenta()
        {
            Naglowek("Dodawanie studenta");
            if (!TryWczytajInt("Nr albumu: ", 1, int.MaxValue, out int nr)) return;

            if (ZnajdzStudenta(nr) != null)
            {
                Komunikat("Student o takim numerze albumu już istnieje.", true);
                return;
            }

            Console.Write("Imię: ");
            string imie = Console.ReadLine() ?? string.Empty;
            Console.Write("Nazwisko: ");
            string nazwisko = Console.ReadLine() ?? string.Empty;

            try
            {
                studenci.Add(new Student(nr, imie, nazwisko));
                Komunikat("Dodano nowego studenta.");
            }
            catch (ArgumentException ex)
            {
                Komunikat($"Błąd danych: {ex.Message}", true);
            }
        }

        private static void EdytujStudenta()
        {
            Naglowek("Edycja danych studenta");
            if (!TryWczytajInt("Nr albumu studenta do edycji: ", 1, int.MaxValue, out int nr)) return;

            Student? s = ZnajdzStudenta(nr);
            if (s is null)
            {
                Komunikat("Nie znaleziono studenta o podanym numerze.", true);
                return;
            }

            Console.WriteLine($"Aktualne dane: {s.Imie} {s.Nazwisko} (album {s.NrAlbumu})");
            Console.Write($"Nowe imię (Enter = pozostaw \"{s.Imie}\"): ");
            string? noweImie = Console.ReadLine();
            Console.Write($"Nowe nazwisko (Enter = pozostaw \"{s.Nazwisko}\"): ");
            string? noweNazwisko = Console.ReadLine();

            try
            {
                if (!string.IsNullOrWhiteSpace(noweImie)) s.Imie = noweImie;
                if (!string.IsNullOrWhiteSpace(noweNazwisko)) s.Nazwisko = noweNazwisko;
                Komunikat("Zaktualizowano dane studenta.");
            }
            catch (ArgumentException ex)
            {
                Komunikat($"Błąd danych: {ex.Message}", true);
            }
        }

        private static void DodajOcene()
        {
            Naglowek("Dodawanie oceny");
            if (!TryWczytajInt("Nr albumu: ", 1, int.MaxValue, out int nr)) return;

            Student? s = ZnajdzStudenta(nr);
            if (s is null)
            {
                Komunikat("Brak studenta o podanym numerze.", true);
                return;
            }

            Console.Write("Ocena (2; 3; 3,5; 4; 4,5; 5): ");
            if (!double.TryParse(Console.ReadLine(), out double ocena))
            {
                Komunikat("Niepoprawny format oceny.", true);
                return;
            }

            try
            {
                s.DodajOcene(ocena);
                Komunikat($"Dodano ocenę {ocena:F1} studentowi {s.Imie} {s.Nazwisko}.");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Komunikat(ex.Message, true);
            }
        }

        private static void UsunOcene()
        {
            Naglowek("Usuwanie oceny");
            if (!TryWczytajInt("Nr albumu: ", 1, int.MaxValue, out int nr)) return;

            Student? s = ZnajdzStudenta(nr);
            if (s is null)
            {
                Komunikat("Brak studenta o podanym numerze.", true);
                return;
            }

            if (s.Oceny.Count == 0)
            {
                Komunikat("Student nie ma jeszcze żadnych ocen.", true);
                return;
            }

            Console.WriteLine($"Oceny studenta {s.Imie} {s.Nazwisko}:");
            for (int i = 0; i < s.Oceny.Count; i++)
            {
                Console.WriteLine($"  [{i + 1}] {s.Oceny[i]:F1}");
            }

            if (!TryWczytajInt($"Numer oceny do usunięcia (1–{s.Oceny.Count}): ", 1, s.Oceny.Count, out int pozycja))
            {
                return;
            }

            double usuwana = s.Oceny[pozycja - 1];
            if (Potwierdz($"Czy na pewno usunąć ocenę {usuwana:F1}?"))
            {
                s.UsunOceneNaPozycji(pozycja - 1);
                Komunikat("Usunięto ocenę.");
            }
            else
            {
                Console.WriteLine("Anulowano usuwanie oceny.");
            }
        }

        private static void UsunStudenta()
        {
            Naglowek("Usuwanie studenta");
            if (!TryWczytajInt("Nr albumu studenta do usunięcia: ", 1, int.MaxValue, out int nr)) return;

            Student? s = ZnajdzStudenta(nr);
            if (s is null)
            {
                Komunikat("Nie znaleziono studenta.", true);
                return;
            }

            Console.WriteLine($"Wybrano: {s.NrAlbumu} {s.Imie} {s.Nazwisko}");
            if (Potwierdz("Czy na pewno usunąć tego studenta z dziennika?"))
            {
                studenci.Remove(s);
                Komunikat("Student został usunięty.");
            }
            else
            {
                Console.WriteLine("Anulowano usunięcie.");
            }
        }

        private static void SzukajStudenta()
        {
            Naglowek("Wyszukiwanie studenta");
            Console.Write("Podaj fragment nazwiska lub imienia: ");
            string fraza = (Console.ReadLine() ?? string.Empty).Trim();

            var pasujacy = studenci.Where(s =>
                s.Nazwisko.Contains(fraza, StringComparison.OrdinalIgnoreCase) ||
                s.Imie.Contains(fraza, StringComparison.OrdinalIgnoreCase)).ToList();

            WyswietlListe(pasujacy);
        }

        private static void WyswietlStatystykeGrupy()
        {
            Naglowek("Statystyka grupy i histogram ocen");
            if (studenci.Count == 0)
            {
                Console.WriteLine("Brak studentów w dzienniku.");
                return;
            }

            List<double> wszystkieOceny = studenci.SelectMany(s => s.Oceny).ToList();
            Console.WriteLine($"Liczba studentów: {studenci.Count}");
            Console.WriteLine($"Liczba wszystkich ocen: {wszystkieOceny.Count}");

            if (wszystkieOceny.Count == 0)
            {
                Console.WriteLine("Brak wystawionych ocen.");
                return;
            }

            double sredniaOcen = wszystkieOceny.Average();
            int liczbaNiedostatecznych = wszystkieOceny.Count(o => o < 3.0);
            double procentZaliczen = (double)(wszystkieOceny.Count - liczbaNiedostatecznych) / wszystkieOceny.Count * 100.0;

            Student najlepszy = studenci.OrderByDescending(s => s.Srednia).First();
            Console.WriteLine($"Średnia wszystkich ocen:       {sredniaOcen:F2}");
            Console.WriteLine($"Procent ocen pozytywnych:      {procentZaliczen:F1}%");
            Console.WriteLine($"Najwyższa średnia studenta:    {najlepszy.Imie} {najlepszy.Nazwisko} ({najlepszy.Srednia:F2})");
            Console.WriteLine();
            Console.WriteLine("Histogram ocen (ćwiczenie 2):");

            double[] skala = Student.DozwolonaSkalaOcen;
            int[] liczniki = new int[skala.Length];
            foreach (double o in wszystkieOceny)
            {
                int idx = Array.IndexOf(skala, o);
                if (idx >= 0) liczniki[idx]++;
            }

            for (int i = 0; i < skala.Length; i++)
            {
                Console.WriteLine($"  {skala[i],3:F1} | {new string('*', liczniki[i])} ({liczniki[i]})");
            }
        }

        private static void EksportujZagrozonych()
        {
            Naglowek("Eksport studentów zagrożonych");

            var zagrozeni = studenci
                .Where(s => s.Oceny.Count > 0 && s.Srednia < 3.0)
                .OrderBy(s => s.Srednia)
                .ToList();

            if (zagrozeni.Count == 0)
            {
                Komunikat("Brak studentów ze średnią poniżej 3,0.");
                return;
            }

            foreach (Student s in zagrozeni)
            {
                Console.WriteLine(s);
            }

            string sciezkaEksportu = Path.Combine(AppContext.BaseDirectory, $"zagrozeni_{DateTime.Now:yyyyMMdd_HHmm}.txt");
            try
            {
                Repo.EksportujZagrozonych(sciezkaEksportu, zagrozeni);
                Komunikat($"\nWyeksportowano {zagrozeni.Count} studentów do pliku: {sciezkaEksportu}");
            }
            catch (IOException ex)
            {
                Komunikat($"Błąd eksportu: {ex.Message}", true);
            }
        }

        private static bool TryWczytajInt(string komunikat, int min, int max, out int wartosc)
        {
            while (true)
            {
                Console.Write(komunikat);
                string? wejscie = Console.ReadLine();
                if (wejscie is null)
                {
                    wartosc = 0;
                    return false;
                }

                if (int.TryParse(wejscie, out wartosc) && wartosc >= min && wartosc <= max)
                {
                    return true;
                }

                Komunikat($"Błąd! Podaj liczbę całkowitą z zakresu {min}..{max}.", true);
            }
        }
    }
}
