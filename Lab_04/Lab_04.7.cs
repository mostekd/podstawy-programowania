/*
 * Polecenie 7. Lista obiektów
 *
 * Na podstawie listingu 4.5 utwórz listę List<Student> z co najmniej pięcioma studentami i ocenami.
 * Wyświetl: studentów posortowanych według średniej, studenta z najwyższą średnią,
 * liczbę studentów ze średnią >= 4,0.
 * Następnie zapisz listę do pliku CSV i odczytaj ją z powrotem do nowej listy (łączenie części 1 i 2).
 */

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Lab04
{
    class Student
    {
        private string nazwisko = string.Empty;
        private readonly List<double> oceny = new List<double>();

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

        public string Imie { get; set; }
        public int NrAlbumu { get; }
        public IReadOnlyList<double> Oceny => oceny;
        public double Srednia => oceny.Count == 0 ? 0.0 : oceny.Average();

        public Student(string imie, string nazwisko, int nrAlbumu)
        {
            if (nrAlbumu <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(nrAlbumu), "Numer albumu musi być dodatni.");
            }

            Imie = string.IsNullOrWhiteSpace(imie) ? "Nieznane" : imie.Trim();
            Nazwisko = nazwisko;
            NrAlbumu = nrAlbumu;
        }

        public void DodajOcene(double ocena)
        {
            double[] dozwolone = { 2.0, 3.0, 3.5, 4.0, 4.5, 5.0 };
            if (Array.IndexOf(dozwolone, ocena) < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(ocena), $"Niedozwolona ocena: {ocena}.");
            }
            oceny.Add(ocena);
        }

        public override string ToString() =>
            $"{NrAlbumu,-7} {Nazwisko,-14} {Imie,-10} | oceny: {string.Join(", ", oceny),-18} | śr.: {Srednia:F2}";
    }

    class Program
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            List<Student> studenci = new List<Student>
            {
                UtworzStudenta("Anna", "Nowak", 10101, 5.0, 4.5, 5.0),
                UtworzStudenta("Piotr", "Wiśniewski", 10102, 3.0, 3.5, 3.0),
                UtworzStudenta("Katarzyna", "Zielińska", 10103, 4.0, 4.5, 4.0, 4.5),
                UtworzStudenta("Marek", "Kowalski", 10104, 2.0, 3.0, 3.5),
                UtworzStudenta("Julia", "Kamińska", 10105, 5.0, 5.0, 4.5, 5.0)
            };

            // 1. Sortowanie według średniej (malejąco)
            var posortowani = studenci.OrderByDescending(s => s.Srednia).ToList();

            Console.WriteLine("=== Studenci posortowani malejąco według średniej ===");
            foreach (Student s in posortowani)
            {
                Console.WriteLine(s);
            }

            // 2. Student z najwyższą średnią i liczba studentów ze średnią >= 4,0
            Student najlepszy = posortowani[0];
            int liczbaDobrych = studenci.Count(s => s.Srednia >= 4.0);

            Console.WriteLine();
            Console.WriteLine($"Najwyższa średnia:             {najlepszy.Imie} {najlepszy.Nazwisko} ({najlepszy.Srednia:F2})");
            Console.WriteLine($"Liczba studentów ze śr. >= 4,0: {liczbaDobrych}");

            // 3. Zapis listy do pliku CSV i odczyt z powrotem do nowej listy
            string sciezkaCsv = Path.Combine(AppContext.BaseDirectory, "studenci_lab04_7.csv");
            ZapiszDoCsv(sciezkaCsv, studenci);
            List<Student> wczytani = WczytajZCsv(sciezkaCsv);

            Console.WriteLine();
            Console.WriteLine($"=== Lista odczytana z pliku CSV ({Path.GetFileName(sciezkaCsv)}) ===");
            foreach (Student s in wczytani)
            {
                Console.WriteLine(s);
            }
        }

        private static Student UtworzStudenta(string imie, string nazwisko, int album, params double[] oceny)
        {
            var student = new Student(imie, nazwisko, album);
            foreach (double ocena in oceny)
            {
                student.DodajOcene(ocena);
            }
            return student;
        }

        private static void ZapiszDoCsv(string sciezka, List<Student> lista)
        {
            var linie = new List<string> { "nr_albumu;imie;nazwisko;oceny" };
            foreach (Student s in lista)
            {
                string ocenyTekst = string.Join(",", s.Oceny.Select(o => o.ToString(Inv)));
                linie.Add($"{s.NrAlbumu};{s.Imie};{s.Nazwisko};{ocenyTekst}");
            }

            File.WriteAllLines(sciezka, linie, Encoding.UTF8);
        }

        private static List<Student> WczytajZCsv(string sciezka)
        {
            var wynik = new List<Student>();
            if (!File.Exists(sciezka))
            {
                return wynik;
            }

            foreach (string linia in File.ReadLines(sciezka, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(linia) || linia.StartsWith("nr_albumu;", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string[] pola = linia.Split(';');
                if (pola.Length < 3 || !int.TryParse(pola[0], NumberStyles.Integer, Inv, out int album))
                {
                    continue;
                }

                try
                {
                    var s = new Student(pola[1], pola[2], album);
                    if (pola.Length > 3 && !string.IsNullOrWhiteSpace(pola[3]))
                    {
                        foreach (string ocenaStr in pola[3].Split(',', StringSplitOptions.RemoveEmptyEntries))
                        {
                            if (double.TryParse(ocenaStr, NumberStyles.Float, Inv, out double ocena))
                            {
                                s.DodajOcene(ocena);
                            }
                        }
                    }
                    wynik.Add(s);
                }
                catch (ArgumentException)
                {
                    // Pominięcie uszkodzonego rekordu
                }
            }

            return wynik;
        }
    }
}
