/*
 * Polecenie 11. Interfejs IComparable
 *
 * Zaimplementuj w klasie Student interfejs IComparable<Student> (metoda int CompareTo(Student inny)
 * – porządek według nazwiska, a przy równych nazwiskach według imienia).
 * Sprawdź, że lista.Sort() bez argumentów sortuje teraz studentów.
 * Następnie posortuj listę według średniej malejąco, przekazując wyrażenie lambda:
 * lista.Sort((a, b) => b.Srednia.CompareTo(a.Srednia));.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lab04
{
    class Student : IComparable<Student>
    {
        public int NrAlbumu { get; }
        public string Imie { get; }
        public string Nazwisko { get; }
        public List<double> Oceny { get; } = new List<double>();
        public double Srednia => Oceny.Count == 0 ? 0.0 : Oceny.Average();

        public Student(int nrAlbumu, string imie, string nazwisko, params double[] oceny)
        {
            if (nrAlbumu <= 0) throw new ArgumentOutOfRangeException(nameof(nrAlbumu));
            if (string.IsNullOrWhiteSpace(imie)) throw new ArgumentException("Puste imię.", nameof(imie));
            if (string.IsNullOrWhiteSpace(nazwisko)) throw new ArgumentException("Puste nazwisko.", nameof(nazwisko));

            NrAlbumu = nrAlbumu;
            Imie = imie.Trim();
            Nazwisko = nazwisko.Trim();
            Oceny.AddRange(oceny);
        }

        public int CompareTo(Student? inny)
        {
            if (inny is null) return 1;

            int wynikNazwisko = string.Compare(Nazwisko, inny.Nazwisko, StringComparison.CurrentCultureIgnoreCase);
            if (wynikNazwisko != 0)
            {
                return wynikNazwisko;
            }

            return string.Compare(Imie, inny.Imie, StringComparison.CurrentCultureIgnoreCase);
        }

        public override string ToString() => $"{NrAlbumu,-7} {Nazwisko,-14} {Imie,-12} | śr.: {Srednia:F2}";
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            List<Student> lista = new List<Student>
            {
                new Student(1001, "Zofia", "Nowak", 4.5, 5.0),
                new Student(1002, "Jan", "Kowalski", 3.5, 4.0),
                new Student(1003, "Adam", "Nowak", 5.0, 5.0),
                new Student(1004, "Marek", "Wiśniewski", 3.0, 3.5),
                new Student(1005, "Barbara", "Nowak", 4.0, 4.0)
            };

            Console.WriteLine("=== Lista początkowa ===");
            foreach (Student s in lista) Console.WriteLine(s);

            // Sortowanie domyślne (IComparable<Student>: nazwisko, potem imię)
            lista.Sort();
            Console.WriteLine();
            Console.WriteLine("=== Po wywołaniu lista.Sort() (wg nazwiska i imienia) ===");
            foreach (Student s in lista) Console.WriteLine(s);

            // Sortowanie z wyrażeniem lambda według średniej malejąco
            lista.Sort((a, b) => b.Srednia.CompareTo(a.Srednia));
            Console.WriteLine();
            Console.WriteLine("=== Po sortowaniu według średniej malejąco (lambda) ===");
            foreach (Student s in lista) Console.WriteLine(s);
        }
    }
}
