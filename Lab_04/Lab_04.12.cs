/*
 * Polecenie 12. System biblioteczny
 *
 * Zaprojektuj klasy: abstrakcyjna Pozycja (sygnatura, tytuł, rok, bool Wypozyczona),
 * pochodne Ksiazka (autor, liczba stron), PlytaWinylowa (wykonawca, prędkość obrotowa 33⅓/45,
 * liczba utworów), Czasopismo (numer).
 * Metoda abstrakcyjna int MaksDniWypozyczenia() (różna dla typów).
 * Klasa Biblioteka przechowuje listę pozycji i udostępnia metody Wypozycz, Zwroc, Szukaj(string fraza).
 * Narysuj diagram klas na kartce przed rozpoczęciem kodowania.
 *
 * Diagram klas (notacja UML):
 *
 *   +----------------------------------------------------+
 *   |                <<abstract>> Pozycja                |
 *   +----------------------------------------------------+
 *   | + Sygnatura: string                                |
 *   | + Tytul: string                                    |
 *   | + Rok: int                                         |
 *   | + Wypozyczona: bool                                |
 *   +----------------------------------------------------+
 *   | + MaksDniWypozyczenia(): int  <<abstract>>         |
 *   | + OznaczWypozyczenie(): bool                       |
 *   | + OznaczZwrot(): bool                              |
 *   | + CzyPasuje(fraza: string): bool  <<virtual>>      |
 *   +----------------------------------------------------+
 *            ^                 ^                 ^
 *            |                 |                 |
 *   +----------------+ +------------------+ +----------------+
 *   |    Ksiazka     | |  PlytaWinylowa   | |   Czasopismo   |
 *   +----------------+ +------------------+ +----------------+
 *   | + Autor        | | + Wykonawca      | | + Numer        |
 *   | + LiczbaStron  | | + PredkoscObr    | +----------------+
 *   +----------------+ | + LiczbaUtworow  | | Maks: 7 dni    |
 *   | Maks: 30 dni   | +------------------+ +----------------+
 *   +----------------+ | Maks: 14 dni     |
 *                      +------------------+
 *
 *   +----------------------------------------------------+
 *   |                     Biblioteka                     |
 *   +----------------------------------------------------+
 *   | - pozycje: List<Pozycja>                           |
 *   +----------------------------------------------------+
 *   | + Dodaj(p: Pozycja): void                          |
 *   | + Wypozycz(sygnatura: string): bool                |
 *   | + Zwroc(sygnatura: string): bool                   |
 *   | + Szukaj(fraza: string): List<Pozycja>             |
 *   +----------------------------------------------------+
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lab04
{
    abstract class Pozycja
    {
        public string Sygnatura { get; }
        public string Tytul { get; }
        public int Rok { get; }
        public bool Wypozyczona { get; private set; }

        protected Pozycja(string sygnatura, string tytul, int rok)
        {
            if (string.IsNullOrWhiteSpace(sygnatura))
                throw new ArgumentException("Sygnatura nie może być pusta.", nameof(sygnatura));
            if (string.IsNullOrWhiteSpace(tytul))
                throw new ArgumentException("Tytuł nie może być pusty.", nameof(tytul));
            if (rok < 1400 || rok > DateTime.Now.Year + 1)
                throw new ArgumentOutOfRangeException(nameof(rok), "Niepoprawny rok wydania.");

            Sygnatura = sygnatura.Trim();
            Tytul = tytul.Trim();
            Rok = rok;
        }

        public abstract int MaksDniWypozyczenia();

        public bool OznaczWypozyczenie()
        {
            if (Wypozyczona) return false;
            Wypozyczona = true;
            return true;
        }

        public bool OznaczZwrot()
        {
            if (!Wypozyczona) return false;
            Wypozyczona = false;
            return true;
        }

        public virtual bool CzyPasuje(string fraza)
        {
            return Sygnatura.Contains(fraza, StringComparison.OrdinalIgnoreCase) ||
                   Tytul.Contains(fraza, StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            string status = Wypozyczona ? "WYPOŻYCZONA" : "dostępna   ";
            return $"[{Sygnatura,-7}] {Tytul,-28} ({Rok}) | {status} | maks. {MaksDniWypozyczenia(),2} dni";
        }
    }

    class Ksiazka : Pozycja
    {
        public string Autor { get; }
        public int LiczbaStron { get; }

        public Ksiazka(string sygnatura, string tytul, int rok, string autor, int liczbaStron)
            : base(sygnatura, tytul, rok)
        {
            if (string.IsNullOrWhiteSpace(autor)) throw new ArgumentException("Autor nie może być pusty.", nameof(autor));
            if (liczbaStron <= 0) throw new ArgumentOutOfRangeException(nameof(liczbaStron));

            Autor = autor.Trim();
            LiczbaStron = liczbaStron;
        }

        public override int MaksDniWypozyczenia() => 30;

        public override bool CzyPasuje(string fraza) =>
            base.CzyPasuje(fraza) || Autor.Contains(fraza, StringComparison.OrdinalIgnoreCase);

        public override string ToString() => base.ToString() + $" | Książka: {Autor}, {LiczbaStron} str.";
    }

    class PlytaWinylowa : Pozycja
    {
        public string Wykonawca { get; }
        public string PredkoscObrotowa { get; }
        public int LiczbaUtworow { get; }

        public PlytaWinylowa(string sygnatura, string tytul, int rok, string wykonawca, string predkoscObrotowa, int liczbaUtworow)
            : base(sygnatura, tytul, rok)
        {
            if (string.IsNullOrWhiteSpace(wykonawca))
                throw new ArgumentException("Wykonawca nie może być pusty.", nameof(wykonawca));
            if (predkoscObrotowa != "33⅓" && predkoscObrotowa != "33.3" && predkoscObrotowa != "45")
                throw new ArgumentException("Prędkość obrotowa musi wynosić 33⅓ (lub 33.3) albo 45.", nameof(predkoscObrotowa));
            if (liczbaUtworow <= 0)
                throw new ArgumentOutOfRangeException(nameof(liczbaUtworow));

            Wykonawca = wykonawca.Trim();
            PredkoscObrotowa = predkoscObrotowa == "33.3" ? "33⅓" : predkoscObrotowa;
            LiczbaUtworow = liczbaUtworow;
        }

        public override int MaksDniWypozyczenia() => 14;

        public override bool CzyPasuje(string fraza) =>
            base.CzyPasuje(fraza) || Wykonawca.Contains(fraza, StringComparison.OrdinalIgnoreCase);

        public override string ToString() =>
            base.ToString() + $" | Winyl: {Wykonawca}, {PredkoscObrotowa} obr./min, {LiczbaUtworow} utw.";
    }

    class Czasopismo : Pozycja
    {
        public int Numer { get; }

        public Czasopismo(string sygnatura, string tytul, int rok, int numer)
            : base(sygnatura, tytul, rok)
        {
            if (numer <= 0) throw new ArgumentOutOfRangeException(nameof(numer));
            Numer = numer;
        }

        public override int MaksDniWypozyczenia() => 7;

        public override string ToString() => base.ToString() + $" | Czasopismo nr {Numer}";
    }

    class Biblioteka
    {
        private readonly List<Pozycja> pozycje = new List<Pozycja>();

        public void Dodaj(Pozycja pozycja)
        {
            if (pozycja is null) throw new ArgumentNullException(nameof(pozycja));
            if (pozycje.Any(p => p.Sygnatura.Equals(pozycja.Sygnatura, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException($"Pozycja o sygnaturze {pozycja.Sygnatura} już istnieje.");
            }
            pozycje.Add(pozycja);
        }

        public bool Wypozycz(string sygnatura)
        {
            Pozycja? p = pozycje.FirstOrDefault(x => x.Sygnatura.Equals(sygnatura, StringComparison.OrdinalIgnoreCase));
            return p != null && p.OznaczWypozyczenie();
        }

        public bool Zwroc(string sygnatura)
        {
            Pozycja? p = pozycje.FirstOrDefault(x => x.Sygnatura.Equals(sygnatura, StringComparison.OrdinalIgnoreCase));
            return p != null && p.OznaczZwrot();
        }

        public List<Pozycja> Szukaj(string fraza)
        {
            if (string.IsNullOrWhiteSpace(fraza)) return new List<Pozycja>(pozycje);
            return pozycje.Where(p => p.CzyPasuje(fraza.Trim())).ToList();
        }

        public void WyswietlKatalog()
        {
            foreach (Pozycja p in pozycje)
            {
                Console.WriteLine(p);
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Biblioteka biblioteka = new Biblioteka();
            biblioteka.Dodaj(new Ksiazka("K-001", "C#. Praktyczny kurs", 2024, "Marcin Lis", 480));
            biblioteka.Dodaj(new Ksiazka("K-002", "Czysty kod", 2010, "Robert C. Martin", 424));
            biblioteka.Dodaj(new PlytaWinylowa("W-101", "Kind of Blue", 1959, "Miles Davis", "33⅓", 5));
            biblioteka.Dodaj(new Czasopismo("C-205", "Programista", 2026, 118));

            Console.WriteLine("=== Katalog początkowy ===");
            biblioteka.WyswietlKatalog();

            Console.WriteLine();
            Console.WriteLine($"Wypożyczenie K-001:           {biblioteka.Wypozycz("K-001")}");
            Console.WriteLine($"Ponowne wypożyczenie K-001:   {biblioteka.Wypozycz("K-001")} (oczekiwane False)");
            Console.WriteLine($"Wypożyczenie W-101:           {biblioteka.Wypozycz("W-101")}");
            Console.WriteLine($"Zwrot K-001:                  {biblioteka.Zwroc("K-001")}");

            Console.WriteLine();
            Console.WriteLine("=== Wyniki wyszukiwania frazy \"Davis\" ===");
            foreach (Pozycja p in biblioteka.Szukaj("Davis"))
            {
                Console.WriteLine(p);
            }

            Console.WriteLine();
            Console.WriteLine("=== Katalog końcowy ===");
            biblioteka.WyswietlKatalog();
        }
    }
}
