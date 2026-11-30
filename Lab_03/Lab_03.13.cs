/*
 * Polecenie 13. Fibonacci – pomiar i wnioski
 *
 * Dla n od 1 do 40 zmierz czas działania FibRek, FibMemo i FibIter (instrukcja 6, zadanie 13).
 * Wyniki wyświetl w tabeli. Wyznacz stosunek liczby wywołań dla kolejnych n – do jakiej wartości dąży?
 * (wskazówka: złoty podział ≈ 1,618, polecenie 8 z ćwiczenia 1).
 */

using System;
using System.Diagnostics;
using System.Text;

namespace Lab03
{
    class Program
    {
        private static long wywolaniaRek = 0;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine($"{"n",3} | {"F(n)",11} | {"Wywołania Rek",14} | {"Stosunek",9} | {"Rek [ms]",10} | {"Memo [ms]",10} | {"Iter [ms]",10}");
            Console.WriteLine(new string('-', 83));

            long poprzednieWywolania = 0;
            double ostatniStosunek = 0.0;

            for (int n = 1; n <= 40; n++)
            {
                wywolaniaRek = 0;
                Stopwatch sw = Stopwatch.StartNew();
                long fRek = FibRek(n);
                sw.Stop();
                double czasRek = sw.Elapsed.TotalMilliseconds;

                long[] pamiec = new long[n + 1];
                sw.Restart();
                long fMemo = FibMemo(n, pamiec);
                sw.Stop();
                double czasMemo = sw.Elapsed.TotalMilliseconds;

                sw.Restart();
                long fIter = FibIter(n);
                sw.Stop();
                double czasIter = sw.Elapsed.TotalMilliseconds;

                if (fRek != fMemo || fRek != fIter)
                {
                    Console.WriteLine($"Błąd spójności wyników dla n = {n}!");
                    return;
                }

                string stosunekTekst = "-";
                if (poprzednieWywolania > 0)
                {
                    ostatniStosunek = (double)wywolaniaRek / poprzednieWywolania;
                    stosunekTekst = $"{ostatniStosunek:F6}";
                }
                poprzednieWywolania = wywolaniaRek;

                Console.WriteLine($"{n,3} | {fRek,11} | {wywolaniaRek,14:N0} | {stosunekTekst,9} | {czasRek,10:F3} | {czasMemo,10:F4} | {czasIter,10:F4}");
            }

            double zlotyPodzial = (Math.Sqrt(5.0) + 1.0) / 2.0;
            Console.WriteLine();
            Console.WriteLine($"Stosunek liczby wywołań dla n=40 / n=39: {ostatniStosunek:F6}");
            Console.WriteLine($"Złoty podział φ = (√5 + 1)/2:          {zlotyPodzial:F6}");
            Console.WriteLine("Wniosek: Liczba wywołań naiwnej rekurencji rośnie wykładniczo jak Θ(φⁿ),");
            Console.WriteLine("natomiast memoizacja i wersja iteracyjna działają w czasie liniowym O(n).");
        }

        static long FibRek(int n)
        {
            wywolaniaRek++;
            return n < 2 ? n : FibRek(n - 1) + FibRek(n - 2);
        }

        static long FibMemo(int n, long[] pamiec)
        {
            if (n < 2) return n;
            if (pamiec[n] != 0) return pamiec[n];
            return pamiec[n] = FibMemo(n - 1, pamiec) + FibMemo(n - 2, pamiec);
        }

        static long FibIter(int n)
        {
            long a = 0, b = 1;
            for (int i = 0; i < n; i++)
            {
                (a, b) = (b, a + b);
            }
            return a;
        }
    }
}
