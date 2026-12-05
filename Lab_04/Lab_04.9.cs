/*
 * Polecenie 9. Hierarchia figur geometrycznych
 *
 * Zdefiniuj abstrakcyjną klasę Figura z właściwością Nazwa oraz metodami abstrakcyjnymi
 * double Pole() i double Obwod() i przesłoniętą metodą ToString().
 * Utwórz klasy pochodne Kolo, Prostokat, Trojkat (z walidacją w konstruktorach – wyjątki)
 * oraz Kwadrat dziedziczący po Prostokat.
 * W Main utwórz listę List<Figura> z kilkunastoma losowymi figurami, wyświetl je posortowane
 * według pola i oblicz łączne pole figur każdego typu.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lab04
{
    abstract class Figura
    {
        public abstract string Nazwa { get; }
        public abstract double Pole();
        public abstract double Obwod();

        public override string ToString() =>
            $"{Nazwa,-10} | Pole: {Pole(),9:F2} | Obwód: {Obwod(),9:F2}";
    }

    class Kolo : Figura
    {
        public double Promien { get; }
        public override string Nazwa => "Koło";

        public Kolo(double promien)
        {
            if (promien <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(promien), "Promień koła musi być dodatni.");
            }
            Promien = promien;
        }

        public override double Pole() => Math.PI * Promien * Promien;
        public override double Obwod() => 2.0 * Math.PI * Promien;
        public override string ToString() => base.ToString() + $" (r={Promien:F1})";
    }

    class Prostokat : Figura
    {
        public double A { get; }
        public double B { get; }
        public override string Nazwa => "Prostokąt";

        public Prostokat(double a, double b)
        {
            if (a <= 0 || b <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(a), "Boki prostokąta muszą być dodatnie.");
            }
            A = a;
            B = b;
        }

        public override double Pole() => A * B;
        public override double Obwod() => 2.0 * (A + B);
        public override string ToString() => base.ToString() + $" (a={A:F1}, b={B:F1})";
    }

    class Kwadrat : Prostokat
    {
        public override string Nazwa => "Kwadrat";

        public Kwadrat(double bok) : base(bok, bok)
        {
        }

        public override string ToString() => $"{Nazwa,-10} | Pole: {Pole(),9:F2} | Obwód: {Obwod(),9:F2} (a={A:F1})";
    }

    class Trojkat : Figura
    {
        public double A { get; }
        public double B { get; }
        public double C { get; }
        public override string Nazwa => "Trójkąt";

        public Trojkat(double a, double b, double c)
        {
            if (a <= 0 || b <= 0 || c <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(a), "Boki trójkąta muszą być dodatnie.");
            }
            if (a + b <= c || a + c <= b || b + c <= a)
            {
                throw new ArgumentException("Z podanych odcinków nie można zbudować trójkąta.");
            }

            A = a;
            B = b;
            C = c;
        }

        public override double Pole()
        {
            double p = Obwod() / 2.0;
            return Math.Sqrt(p * (p - A) * (p - B) * (p - C));
        }

        public override double Obwod() => A + B + C;
        public override string ToString() => base.ToString() + $" ({A:F1}, {B:F1}, {C:F1})";
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Demonstracja walidacji wyjątkami w konstruktorach
            try
            {
                _ = new Trojkat(1, 2, 10);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Test walidacji trójkąta (1, 2, 10): {ex.Message}\n");
            }

            // Utworzenie listy 16 losowych figur
            const int LiczbaFigur = 16;
            List<Figura> figury = new List<Figura>(LiczbaFigur);

            for (int i = 0; i < LiczbaFigur; i++)
            {
                int typ = Random.Shared.Next(0, 4);
                switch (typ)
                {
                    case 0:
                        figury.Add(new Kolo(Random.Shared.Next(1, 11)));
                        break;
                    case 1:
                        figury.Add(new Prostokat(Random.Shared.Next(1, 12), Random.Shared.Next(1, 12)));
                        break;
                    case 2:
                        figury.Add(new Kwadrat(Random.Shared.Next(1, 12)));
                        break;
                    case 3:
                        // Gwarantowane spełnienie nierówności trójkąta
                        double a = Random.Shared.Next(4, 12);
                        double b = Random.Shared.Next(4, 12);
                        double minC = Math.Abs(a - b) + 1;
                        double maxC = a + b - 1;
                        double c = Random.Shared.Next((int)minC, (int)maxC + 1);
                        figury.Add(new Trojkat(a, b, c));
                        break;
                }
            }

            // Sortowanie według pola rosnąco
            figury.Sort((f1, f2) => f1.Pole().CompareTo(f2.Pole()));

            Console.WriteLine("=== Figury posortowane według pola (rosnąco) ===");
            foreach (Figura f in figury)
            {
                Console.WriteLine(f);
            }

            // Łączne pole figur każdego typu
            Console.WriteLine();
            Console.WriteLine("=== Łączne pole figur według typu ===");
            foreach (var grupa in figury.GroupBy(f => f.Nazwa).OrderBy(g => g.Key))
            {
                double sumaPol = grupa.Sum(f => f.Pole());
                Console.WriteLine($"{grupa.Key,-10} | liczba: {grupa.Count(),2} | łączne pole: {sumaPol,9:F2}");
            }
        }
    }
}
