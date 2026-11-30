/*
 * Polecenie 16. Gra „Zgadnij liczbę” – wersja rozbudowana
 *
 * Komputer losuje liczbę z przedziału 1–100 (Random.Shared.Next(1, 101)). Użytkownik ma 7 prób.
 * Po każdej nieudanej próbie program podpowiada „za mało” / „za dużo” i podaje liczbę pozostałych prób.
 * Niepoprawne dane (nie-liczba, liczba spoza zakresu) nie zużywają próby.
 * Po zakończeniu gry program pyta, czy zagrać ponownie (t/n).
 * Pytanie analityczne: dlaczego przy optymalnej strategii 7 prób zawsze wystarcza? (wskazówka: 2^7 = 128).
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

            /*
             * Odpowiedź na pytanie analityczne:
             * Przy strategii wyszukiwania binarnego (wybieranie środka aktualnego przedziału)
             * każda odpowiedź „za mało” / „za dużo” dzieli zbiór możliwości na połowę.
             * Ponieważ 2^7 = 128 >= 100, po 7 porównaniach zbiór kandydatów zawęża się co najwyżej do 1 liczby.
             */

            const int MaxProb = 7;
            bool grajPonownie = true;

            while (grajPonownie)
            {
                int wylosowana = Random.Shared.Next(1, 101);
                int pozostaleProby = MaxProb;
                bool odgadnieto = false;

                Console.WriteLine("=== GRA: ZGADNIJ LICZBĘ (1–100) ===");
                Console.WriteLine($"Masz {MaxProb} prób na odgadnięcie wylosowanej liczby.");

                while (pozostaleProby > 0)
                {
                    Console.Write($"Podaj liczbę (1–100) [pozostało prób: {pozostaleProby}]: ");
                    string? wejscie = Console.ReadLine();
                    if (wejscie is null)
                    {
                        return;
                    }

                    if (!int.TryParse(wejscie, out int strzal) || strzal < 1 || strzal > 100)
                    {
                        Console.WriteLine("Niepoprawne dane! Wpisz liczbę całkowitą z zakresu 1–100 (próba nie została zużyta).");
                        continue;
                    }

                    pozostaleProby--;

                    if (strzal == wylosowana)
                    {
                        int uzyteProby = MaxProb - pozostaleProby;
                        Console.WriteLine($"Brawo! Odgadłeś liczbę {wylosowana} w {uzyteProby}. próbie.");
                        odgadnieto = true;
                        break;
                    }

                    if (strzal < wylosowana)
                    {
                        Console.WriteLine($"Za mało! Pozostałe próby: {pozostaleProby}");
                    }
                    else
                    {
                        Console.WriteLine($"Za dużo! Pozostałe próby: {pozostaleProby}");
                    }
                }

                if (!odgadnieto)
                {
                    Console.WriteLine($"Niestety, wykorzystałeś wszystkie próby. Wylosowana liczba to: {wylosowana}.");
                }

                Console.WriteLine();
                while (true)
                {
                    Console.Write("Czy chcesz zagrać ponownie? (t/n): ");
                    string? odpowiedz = Console.ReadLine()?.Trim().ToLower();
                    if (odpowiedz is null || odpowiedz == "n" || odpowiedz == "nie")
                    {
                        grajPonownie = false;
                        break;
                    }

                    if (odpowiedz == "t" || odpowiedz == "tak")
                    {
                        grajPonownie = true;
                        Console.WriteLine();
                        break;
                    }

                    Console.WriteLine("Wpisz 't' (tak) lub 'n' (nie).");
                }
            }

            Console.WriteLine("Dziękuję za grę!");
        }
    }
}
