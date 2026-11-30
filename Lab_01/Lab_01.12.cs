/*
 * Polecenie 12. Rok przestępny i liczba dni miesiąca
 *
 * Program wczytuje rok i numer miesiąca, a następnie wyświetla liczbę dni w tym miesiącu.
 * Rok jest przestępny, gdy jest podzielny przez 4 i niepodzielny przez 100 albo podzielny przez 400.
 * Zapisz ten warunek jednym wyrażeniem logicznym.
 * Wynik porównaj z wartością zwracaną przez DateTime.DaysInMonth(rok, miesiac).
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

            int rok;
            while (true)
            {
                Console.Write("Podaj rok (1–9999): ");
                string? wejscie = Console.ReadLine();
                if (wejscie is null) return;
                if (int.TryParse(wejscie, out rok) && rok >= 1 && rok <= 9999) break;
                Console.WriteLine("Błąd! Podaj liczbę całkowitą z zakresu 1–9999.");
            }

            int miesiac;
            while (true)
            {
                Console.Write("Podaj numer miesiąca (1–12): ");
                string? wejscie = Console.ReadLine();
                if (wejscie is null) return;
                if (int.TryParse(wejscie, out miesiac) && miesiac >= 1 && miesiac <= 12) break;
                Console.WriteLine("Błąd! Podaj liczbę całkowitą z zakresu 1–12.");
            }

            // Warunek roku przestępnego zapisany jednym wyrażeniem logicznym
            bool czyPrzestepny = (rok % 4 == 0 && rok % 100 != 0) || (rok % 400 == 0);

            int liczbaDni = miesiac switch
            {
                2 => czyPrzestepny ? 29 : 28,
                4 or 6 or 9 or 11 => 30,
                _ => 31
            };

            int dniSystemowe = DateTime.DaysInMonth(rok, miesiac);

            Console.WriteLine();
            Console.WriteLine($"Rok {rok} {(czyPrzestepny ? "jest" : "nie jest")} przestępny.");
            Console.WriteLine($"Obliczona liczba dni w miesiącu {miesiac}: {liczbaDni}");
            Console.WriteLine($"DateTime.DaysInMonth({rok}, {miesiac}):      {dniSystemowe}");
            Console.WriteLine($"Zgodność wyników: {liczbaDni == dniSystemowe}");
        }
    }
}
