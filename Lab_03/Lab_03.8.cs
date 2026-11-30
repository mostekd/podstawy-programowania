/*
 * Polecenie 8. Przeciążone metody pola figur
 *
 * Zdefiniuj przeciążone metody Pole: Pole(double r) – koło, Pole(double a, double b) – prostokąt,
 * Pole(double a, double b, double c) – trójkąt ze wzoru Herona.
 * Dodaj metodę Pole(int a) dla kwadratu.
 * Którą wersję wybierze kompilator dla wywołań Pole(5), Pole(5.0), Pole(5f)?
 * Sprawdź w debugerze i wyjaśnij.
 */

using System;
using System.Text;

namespace Lab03
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine($"Pole(5)   -> {Pole(5):F2}  (wybrano Pole(int a) – kwadrat)");
            Console.WriteLine($"Pole(5.0) -> {Pole(5.0):F2} (wybrano Pole(double r) – koło)");
            Console.WriteLine($"Pole(5f)  -> {Pole(5f):F2} (wybrano Pole(double r) – koło)");

            Console.WriteLine();
            Console.WriteLine($"Pole(4.0, 6.5)      [prostokąt]     = {Pole(4.0, 6.5):F2}");
            Console.WriteLine($"Pole(3.0, 4.0, 5.0) [trójkąt Heron] = {Pole(3.0, 4.0, 5.0):F2}");

            Console.WriteLine();
            Console.WriteLine("Wyjaśnienie wyboru przeciążenia przez kompilator:");
            Console.WriteLine("- Pole(5)   : literał 5 ma typ int – dokładne dopasowanie do Pole(int a).");
            Console.WriteLine("- Pole(5.0) : literał 5.0 ma typ double – dokładne dopasowanie do Pole(double r).");
            Console.WriteLine("- Pole(5f)  : literał 5f ma typ float. Nie ma wersji Pole(float), więc kompilator");
            Console.WriteLine("              szuka konwersji niejawnej. Typ float konwertuje się niejawnie do double");
            Console.WriteLine("              (bez utraty typu), natomiast nie ma konwersji niejawnej float -> int.");
        }

        static double Pole(int a)
        {
            if (a <= 0) throw new ArgumentOutOfRangeException(nameof(a), "Bok kwadratu musi być dodatni.");
            return (double)a * a;
        }

        static double Pole(double r)
        {
            if (r <= 0) throw new ArgumentOutOfRangeException(nameof(r), "Promień koła musi być dodatni.");
            return Math.PI * r * r;
        }

        static double Pole(double a, double b)
        {
            if (a <= 0 || b <= 0) throw new ArgumentOutOfRangeException(nameof(a), "Boki prostokąta muszą być dodatnie.");
            return a * b;
        }

        static double Pole(double a, double b, double c)
        {
            if (a <= 0 || b <= 0 || c <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(a), "Boki trójkąta muszą być dodatnie.");
            }
            if (a + b <= c || a + c <= b || b + c <= a)
            {
                throw new ArgumentException("Z podanych boków nie można zbudować trójkąta.");
            }

            double p = (a + b + c) / 2.0;
            return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
        }
    }
}
