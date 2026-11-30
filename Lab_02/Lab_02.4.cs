/*
 * Polecenie 4. Banknoty – wersja z tablicą
 *
 * Wróć do polecenia 7 z ćwiczenia 1 (rozkład kwoty na banknoty). Przechowaj nominały w tablicy
 * int[] nominaly = { 500, 200, 100, 50, 20, 10, 5, 2, 1 }; i zastąp powtarzający się kod jedną pętlą.
 * Porównaj długość obu rozwiązań – to przykład zasady DRY (don't repeat yourself).
 */

using System;
using System.Text;

namespace Lab02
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
                if (wejscie is null) return;
                if (int.TryParse(wejscie, out kwota) && kwota >= 0) break;
                Console.WriteLine("Błąd! Podaj nieujemną liczbę całkowitą.");
            }

            if (kwota == 0)
            {
                Console.WriteLine("Kwota wynosi 0 zł – nie potrzeba żadnych banknotów ani monet.");
                return;
            }

            int[] nominaly = { 500, 200, 100, 50, 20, 10, 5, 2, 1 };

            // Zamiast 9 niemal identycznych bloków if (zasada DRY) – jedna pętla po tablicy nominałów
            foreach (int nominal in nominaly)
            {
                int liczba = kwota / nominal;
                kwota %= nominal;

                if (liczba > 0)
                {
                    Console.WriteLine($"{nominal} zł x {liczba}");
                }
            }
        }
    }
}
