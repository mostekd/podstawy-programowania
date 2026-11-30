/*
 * Polecenie 11. Lista liczb wczytywanych do skutku
 *
 * Program wczytuje liczby rzeczywiste do listy List<double>, aż użytkownik wpisze pusty wiersz.
 * Następnie wyświetla liczby posortowane, medianę (uwaga na parzystą liczbę elementów), średnią
 * oraz liczby większe od średniej. Usuń z listy wszystkie wartości ujemne metodą RemoveAll
 * i wyświetl wynik.
 */

using System;
using System.Collections.Generic;
using System.Text;

namespace Lab02
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            List<double> liczby = new List<double>();
            Console.WriteLine("Podawaj liczby rzeczywiste (pusty wiersz kończy wczytywanie):");

            while (true)
            {
                Console.Write($"Liczba #{liczby.Count + 1}: ");
                string? wejscie = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(wejscie))
                {
                    break;
                }

                if (double.TryParse(wejscie, out double wartosc))
                {
                    liczby.Add(wartosc);
                }
                else
                {
                    Console.WriteLine("Błąd! To nie jest poprawna liczba rzeczywista.");
                }
            }

            Console.WriteLine();
            if (liczby.Count == 0)
            {
                Console.WriteLine("Lista jest pusta – nie wprowadzono żadnych liczb.");
                return;
            }

            // Sortowanie listy
            liczby.Sort();
            Console.WriteLine("Liczby posortowane: " + string.Join("; ", liczby));

            // Mediana
            int n = liczby.Count;
            double mediana;
            if (n % 2 == 1)
            {
                mediana = liczby[n / 2];
            }
            else
            {
                mediana = (liczby[n / 2 - 1] + liczby[n / 2]) / 2.0;
            }

            // Średnia
            double suma = 0.0;
            foreach (double x in liczby)
            {
                suma += x;
            }
            double srednia = suma / n;

            Console.WriteLine($"Mediana: {mediana:F2}");
            Console.WriteLine($"Średnia: {srednia:F2}");

            // Liczby większe od średniej
            List<double> wiekszeOdSredniej = new List<double>();
            foreach (double x in liczby)
            {
                if (x > srednia)
                {
                    wiekszeOdSredniej.Add(x);
                }
            }
            Console.WriteLine("Liczby większe od średniej: " +
                (wiekszeOdSredniej.Count > 0 ? string.Join("; ", wiekszeOdSredniej) : "(brak)"));

            // Usunięcie wszystkich liczb ujemnych metodą RemoveAll
            int usuniete = liczby.RemoveAll(x => x < 0);
            Console.WriteLine($"Usunięto wartości ujemnych: {usuniete}");
            Console.WriteLine("Lista po usunięciu liczb ujemnych: " +
                (liczby.Count > 0 ? string.Join("; ", liczby) : "(pusta)"));
        }
    }
}
