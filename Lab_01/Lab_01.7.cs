/*
 * Polecenie 7. Rozkład kwoty na banknoty i monety
 *
 * Wczytaj kwotę całkowitą w złotych (np. 1 788). Wykorzystując wyłącznie operatory / oraz %
 * dla liczb całkowitych, wyznacz najmniejszą liczbę banknotów 500, 200, 100, 50, 20, 10 zł
 * i monet 5, 2, 1 zł potrzebnych do jej wypłacenia. Wyświetl tylko niezerowe pozycje.
 * Wskazówka: po wyznaczeniu liczby banknotów danego nominału n = kwota / nominal zmniejsz kwotę:
 * kwota %= nominal. W tej części nie musisz jeszcze używać pętli ani tablic – do tego zadania wrócisz w ćwiczeniu 2.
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

            int kwota;
            while (true)
            {
                Console.Write("Kwota (liczba całkowita >= 0): ");
                string? wejscie = Console.ReadLine();
                if (wejscie is null)
                {
                    return;
                }

                if (int.TryParse(wejscie, out kwota) && kwota >= 0)
                {
                    break;
                }

                Console.WriteLine("Błąd! Podaj nieujemną liczbę całkowitą.");
            }

            if (kwota == 0)
            {
                Console.WriteLine("Kwota wynosi 0 zł – nie potrzeba żadnych banknotów ani monet.");
                return;
            }

            // Wyznaczanie liczby banknotów i monet wyłącznie za pomocą / i % (bez pętli i tablic)
            int ilosc;

            ilosc = kwota / 500;
            kwota %= 500;
            if (ilosc > 0)
            {
                Console.WriteLine($"500 zł x {ilosc}");
            }

            ilosc = kwota / 200;
            kwota %= 200;
            if (ilosc > 0)
            {
                Console.WriteLine($"200 zł x {ilosc}");
            }

            ilosc = kwota / 100;
            kwota %= 100;
            if (ilosc > 0)
            {
                Console.WriteLine($"100 zł x {ilosc}");
            }

            ilosc = kwota / 50;
            kwota %= 50;
            if (ilosc > 0)
            {
                Console.WriteLine($"50 zł x {ilosc}");
            }

            ilosc = kwota / 20;
            kwota %= 20;
            if (ilosc > 0)
            {
                Console.WriteLine($"20 zł x {ilosc}");
            }

            ilosc = kwota / 10;
            kwota %= 10;
            if (ilosc > 0)
            {
                Console.WriteLine($"10 zł x {ilosc}");
            }

            ilosc = kwota / 5;
            kwota %= 5;
            if (ilosc > 0)
            {
                Console.WriteLine($"5 zł x {ilosc}");
            }

            ilosc = kwota / 2;
            kwota %= 2;
            if (ilosc > 0)
            {
                Console.WriteLine($"2 zł x {ilosc}");
            }

            ilosc = kwota / 1;
            if (ilosc > 0)
            {
                Console.WriteLine($"1 zł x {ilosc}");
            }
        }
    }
}
