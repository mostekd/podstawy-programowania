/*
 * Polecenie 13. Struktura Punkt i ćwiartki układu
 *
 * Rozbuduj strukturę Punkt z listingu 1.11 o metodę string Cwiartka() zwracającą numer ćwiartki
 * układu współrzędnych („I”, „II”, „III”, „IV”) lub informację, że punkt leży na osi albo w początku układu.
 * Wczytaj współrzędne trzech punktów A, B, C, wyświetl ich ćwiartki, długości boków trójkąta ABC
 * oraz informację, czy z punktów da się zbudować trójkąt (nierówność trójkąta)
 * i czy jest on prostokątny (twierdzenie Pitagorasa z tolerancją).
 */

using System;
using System.Text;

namespace Lab01
{
    struct Punkt
    {
        public double X;
        public double Y;

        public Punkt(double x, double y)
        {
            X = x;
            Y = y;
        }

        public double OdlegloscOd(Punkt p)
        {
            double dx = X - p.X;
            double dy = Y - p.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        public string Cwiartka()
        {
            const double Epsilon = 1e-9;

            bool xZero = Math.Abs(X) < Epsilon;
            bool yZero = Math.Abs(Y) < Epsilon;

            if (xZero && yZero)
            {
                return "początek układu współrzędnych (0, 0)";
            }

            if (yZero)
            {
                return "oś OX";
            }

            if (xZero)
            {
                return "oś OY";
            }

            if (X > 0 && Y > 0) return "I";
            if (X < 0 && Y > 0) return "II";
            if (X < 0 && Y < 0) return "III";
            return "IV";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            const double Tolerancja = 1e-6;

            Punkt a = WczytajPunkt("A");
            Punkt b = WczytajPunkt("B");
            Punkt c = WczytajPunkt("C");

            Console.WriteLine();
            Console.WriteLine($"Punkt A({a.X}, {a.Y}) -> położenie: {a.Cwiartka()}");
            Console.WriteLine($"Punkt B({b.X}, {b.Y}) -> położenie: {b.Cwiartka()}");
            Console.WriteLine($"Punkt C({c.X}, {c.Y}) -> położenie: {c.Cwiartka()}");

            double ab = a.OdlegloscOd(b);
            double bc = b.OdlegloscOd(c);
            double ac = a.OdlegloscOd(c);

            Console.WriteLine();
            Console.WriteLine($"Długości boków: |AB| = {ab:F3}, |BC| = {bc:F3}, |AC| = {ac:F3}");

            // Nierówność trójkąta z tolerancją wykluczającą punkty współliniowe
            bool czyTrojkat = (ab + bc > ac + Tolerancja) &&
                              (ab + ac > bc + Tolerancja) &&
                              (bc + ac > ab + Tolerancja);

            if (!czyTrojkat)
            {
                Console.WriteLine("Z podanych punktów NIE można zbudować niezdegenerowanego trójkąta.");
                return;
            }

            Console.WriteLine("Z podanych punktów MOŻNA zbudować trójkąt.");

            // Sortowanie boków rosnąco (bez tablicy, zamiana krotką)
            double s1 = ab, s2 = bc, s3 = ac;
            if (s1 > s2) (s1, s2) = (s2, s1);
            if (s2 > s3) (s2, s3) = (s3, s2);
            if (s1 > s2) (s1, s2) = (s2, s1);

            bool czyProstokatny = Math.Abs(s1 * s1 + s2 * s2 - s3 * s3) < Tolerancja;
            Console.WriteLine($"Czy trójkąt jest prostokątny? {(czyProstokatny ? "Tak" : "Nie")}");
        }

        private static Punkt WczytajPunkt(string nazwa)
        {
            double x = WczytajLiczbe($"Podaj współrzędną X punktu {nazwa}: ");
            double y = WczytajLiczbe($"Podaj współrzędną Y punktu {nazwa}: ");
            return new Punkt(x, y);
        }

        private static double WczytajLiczbe(string komunikat)
        {
            while (true)
            {
                Console.Write(komunikat);
                string? wejscie = Console.ReadLine();
                if (wejscie is null)
                {
                    return 0.0;
                }

                if (double.TryParse(wejscie, out double wartosc))
                {
                    return wartosc;
                }

                Console.WriteLine("Błąd! Podaj poprawną liczbę rzeczywistą.");
            }
        }
    }
}
