/*
 * Polecenie 18. Wzory z gwiazdek
 *
 * Wczytaj wysokość h i za pomocą pętli zagnieżdżonych narysuj:
 * (a) trójkąt prostokątny,
 * (b) piramidę wyśrodkowaną,
 * (c) pusty kwadrat (tylko obwód),
 * (d) literę X w kwadracie h × h.
 */

using System;
using System.Text;

namespace Lab01
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            int h;
            while (true)
            {
                Console.Write("Podaj wysokość h (liczba całkowita >= 1): ");
                string? wejscie = Console.ReadLine();
                if (wejscie is null) return;
                if (int.TryParse(wejscie, out h) && h >= 1) break;
                Console.WriteLine("Błąd! Podaj liczbę całkowitą dodatnią.");
            }

            // (a) Trójkąt prostokątny
            Console.WriteLine();
            Console.WriteLine("(a) Trójkąt prostokątny:");
            for (int w = 1; w <= h; w++)
            {
                for (int k = 1; k <= w; k++)
                {
                    Console.Write('*');
                }
                Console.WriteLine();
            }

            // (b) Piramida wyśrodkowana
            Console.WriteLine();
            Console.WriteLine("(b) Piramida wyśrodkowana:");
            for (int w = 0; w < h; w++)
            {
                for (int s = 0; s < h - 1 - w; s++)
                {
                    Console.Write(' ');
                }
                for (int g = 0; g < 2 * w + 1; g++)
                {
                    Console.Write('*');
                }
                Console.WriteLine();
            }

            // (c) Pusty kwadrat h x h (tylko obwód)
            Console.WriteLine();
            Console.WriteLine("(c) Pusty kwadrat (tylko obwód):");
            for (int w = 0; w < h; w++)
            {
                for (int k = 0; k < h; k++)
                {
                    bool naBrzegu = w == 0 || w == h - 1 || k == 0 || k == h - 1;
                    Console.Write(naBrzegu ? '*' : ' ');
                }
                Console.WriteLine();
            }

            // (d) Litera X w kwadracie h x h
            Console.WriteLine();
            Console.WriteLine("(d) Litera X w kwadracie h x h:");
            for (int w = 0; w < h; w++)
            {
                for (int k = 0; k < h; k++)
                {
                    bool naPrzekatnej = (w == k) || (w + k == h - 1);
                    Console.Write(naPrzekatnej ? '*' : ' ');
                }
                Console.WriteLine();
            }
        }
    }
}
