/*
 * Polecenie 14. Taryfa za przejazd – krotki i warunki złożone
 *
 * Cena biletu zależy od wieku i statusu: dzieci do 7 lat – 0 zł, uczniowie i studenci do 26 lat – 49% zniżki,
 * seniorzy od 70 lat – 0 zł, pozostali – cena pełna 4,40 zł.
 * Dane pasażera przechowaj w krotce (int Wiek, bool Student), a cenę wyznacz jednym wyrażeniem switch
 * ze wzorcami (wskazówka: wzorzec krotki ( < 7, _ ) => 0m). Kwotę wyświetl w formacie walutowym.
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

            const decimal CenaPelna = 4.40m;

            int wiek;
            while (true)
            {
                Console.Write("Podaj wiek pasażera (lata całkowite >= 0): ");
                string? wejscie = Console.ReadLine();
                if (wejscie is null) return;
                if (int.TryParse(wejscie, out wiek) && wiek >= 0) break;
                Console.WriteLine("Błąd! Podaj nieujemną liczbę całkowitą.");
            }

            bool student;
            while (true)
            {
                Console.Write("Czy pasażer jest uczniem lub studentem? (t/n): ");
                string? odp = Console.ReadLine()?.Trim().ToLower();
                if (odp is null) return;
                if (odp == "t" || odp == "tak")
                {
                    student = true;
                    break;
                }
                if (odp == "n" || odp == "nie")
                {
                    student = false;
                    break;
                }

                Console.WriteLine("Błąd! Wpisz 't' (tak) lub 'n' (nie).");
            }

            (int Wiek, bool Student) pasazer = (wiek, student);

            // Granice wieku zgodnie ze wskazówką z polecenia:
            // - dzieci poniżej 7 lat (< 7): 0 zł
            // - seniorzy od 70 lat (>= 70): 0 zł
            // - uczniowie i studenci do 26 lat włącznie (<= 26): 49% zniżki (czyli 51% ceny pełnej)
            decimal cenaBiletu = pasazer switch
            {
                (< 7, _) => 0m,
                (>= 70, _) => 0m,
                (<= 26, true) => Math.Round(CenaPelna * 0.51m, 2, MidpointRounding.AwayFromZero),
                _ => CenaPelna
            };

            Console.WriteLine();
            Console.WriteLine($"Pasażer: wiek {pasazer.Wiek}, uczeń/student: {(pasazer.Student ? "tak" : "nie")}");
            Console.WriteLine($"Cena biletu: {cenaBiletu:C}");
        }
    }
}
