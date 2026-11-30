/*
 * Polecenie 17. Statystyka wczytywanych liczb
 *
 * Program wczytuje kolejne liczby całkowite, aż użytkownik wpisze 0 (zero nie jest wliczane).
 * Następnie wyświetla: liczbę wczytanych wartości, sumę, średnią, wartość najmniejszą i największą
 * oraz liczbę wartości parzystych. Nie używaj tablic – wszystkie statystyki aktualizuj „na bieżąco” w pętli.
 * Obsłuż przypadek, gdy pierwszą liczbą jest 0.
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

            int licznik = 0;
            long suma = 0;
            int min = int.MaxValue;
            int max = int.MinValue;
            int parzyste = 0;

            Console.WriteLine("Podawaj kolejne liczby całkowite (0 kończy wczytywanie):");

            while (true)
            {
                Console.Write($"Liczba #{licznik + 1}: ");
                string? wejscie = Console.ReadLine();
                if (wejscie is null)
                {
                    break;
                }

                if (!int.TryParse(wejscie, out int liczba))
                {
                    Console.WriteLine("Błąd! To nie jest poprawna liczba całkowita.");
                    continue;
                }

                if (liczba == 0)
                {
                    break;
                }

                if (licznik == 0)
                {
                    min = liczba;
                    max = liczba;
                }
                else
                {
                    if (liczba < min) min = liczba;
                    if (liczba > max) max = liczba;
                }

                licznik++;
                suma += liczba;
                if (liczba % 2 == 0)
                {
                    parzyste++;
                }
            }

            Console.WriteLine();
            if (licznik == 0)
            {
                Console.WriteLine("Nie wczytano żadnych liczb różnych od zera.");
                return;
            }

            double srednia = (double)suma / licznik;
            Console.WriteLine("=== Statystyka ===");
            Console.WriteLine($"Liczba wczytanych wartości: {licznik}");
            Console.WriteLine($"Suma:                       {suma}");
            Console.WriteLine($"Średnia:                    {srednia:F2}");
            Console.WriteLine($"Minimum:                    {min}");
            Console.WriteLine($"Maksimum:                   {max}");
            Console.WriteLine($"Liczba wartości parzystych: {parzyste}");
        }
    }
}
