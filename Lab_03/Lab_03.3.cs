/*
 * Polecenie 3. Rysowanie figur z parametrami domyślnymi
 *
 * Napisz metodę void Prostokat(int szer, int wys, char znak = '*', bool wypelniony = true)
 * rysującą prostokąt w konsoli oraz metodę void Ramka(string tekst, char znak = '#')
 * rysującą ramkę dopasowaną do długości tekstu.
 * Wywołaj metody z różnymi kombinacjami argumentów, w tym z argumentami nazwanymi
 * (np. Prostokat(10, 3, wypelniony: false)).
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

            Console.WriteLine("1. Prostokat(6, 4) – wszystkie parametry domyślne:");
            Prostokat(6, 4);

            Console.WriteLine();
            Console.WriteLine("2. Prostokat(8, 3, '+') – własny znak, wypełniony:");
            Prostokat(8, 3, '+');

            Console.WriteLine();
            Console.WriteLine("3. Prostokat(10, 3, wypelniony: false) – argument nazwany:");
            Prostokat(10, 3, wypelniony: false);

            Console.WriteLine();
            Console.WriteLine("4. Prostokat(wys: 4, szer: 12, znak: '@', wypelniony: false) – kolejność dowolna:");
            Prostokat(wys: 4, szer: 12, znak: '@', wypelniony: false);

            Console.WriteLine();
            Console.WriteLine("5. Ramka z domyślnym znakiem '#':");
            Ramka("Podstawy programowania w C#");

            Console.WriteLine();
            Console.WriteLine("6. Ramka z własnym znakiem (argument nazwany):");
            Ramka(znak: '*', tekst: "Ćwiczenie 3 – Metody");
        }

        static void Prostokat(int szer, int wys, char znak = '*', bool wypelniony = true)
        {
            if (szer <= 0 || wys <= 0)
            {
                Console.WriteLine("Szerokość i wysokość prostokąta muszą być dodatnie.");
                return;
            }

            for (int w = 0; w < wys; w++)
            {
                for (int k = 0; k < szer; k++)
                {
                    bool naBrzegu = w == 0 || w == wys - 1 || k == 0 || k == szer - 1;
                    Console.Write(wypelniony || naBrzegu ? znak : ' ');
                }
                Console.WriteLine();
            }
        }

        static void Ramka(string tekst, char znak = '#')
        {
            string bezpiecznyTekst = tekst ?? string.Empty;
            string liniaPozioma = new string(znak, bezpiecznyTekst.Length + 4);

            Console.WriteLine(liniaPozioma);
            Console.WriteLine($"{znak} {bezpiecznyTekst} {znak}");
            Console.WriteLine(liniaPozioma);
        }
    }
}
