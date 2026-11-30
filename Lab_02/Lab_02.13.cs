/*
 * Polecenie 13. Sprawdzanie nawiasów stosem
 *
 * Napisz program, który sprawdza, czy w wyrażeniu wpisanym przez użytkownika nawiasy ( ) [ ] { }
 * są poprawnie sparowane, np. {[a+b]*(c-d)} – poprawne, ([)] – niepoprawne.
 * Użyj Stack<char>: nawias otwierający odkładaj na stos, zamykający porównuj ze zdjętym ze stosu.
 * Wskaż pozycję pierwszego błędu.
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

            Console.Write("Wpisz wyrażenie do sprawdzenia nawiasów: ");
            string? wyrazenie = Console.ReadLine();

            if (wyrazenie is null)
            {
                return;
            }

            Stack<char> stosNawiasow = new Stack<char>();
            Stack<int> stosPozycji = new Stack<int>();

            int pozycjaBledu = -1;
            string opisBledu = string.Empty;

            for (int i = 0; i < wyrazenie.Length; i++)
            {
                char znak = wyrazenie[i];

                if (znak == '(' || znak == '[' || znak == '{')
                {
                    stosNawiasow.Push(znak);
                    stosPozycji.Push(i);
                }
                else if (znak == ')' || znak == ']' || znak == '}')
                {
                    if (stosNawiasow.Count == 0)
                    {
                        pozycjaBledu = i;
                        opisBledu = $"nadmiarowy nawias zamykający '{znak}' (brak otwarcia)";
                        break;
                    }

                    char otwierajacy = stosNawiasow.Pop();
                    stosPozycji.Pop();

                    if (!CzyPasuja(otwierajacy, znak))
                    {
                        pozycjaBledu = i;
                        opisBledu = $"oczekiwano zamknięcia dla '{otwierajacy}', a napotkano '{znak}'";
                        break;
                    }
                }
            }

            if (pozycjaBledu == -1 && stosNawiasow.Count > 0)
            {
                // Pierwszy niedomknięty nawias znajduje się najgłębiej na stosie (najwcześniejsza pozycja)
                while (stosPozycji.Count > 1)
                {
                    stosPozycji.Pop();
                    stosNawiasow.Pop();
                }

                pozycjaBledu = stosPozycji.Peek();
                char niedomkniety = stosNawiasow.Peek();
                opisBledu = $"niedomknięty nawias otwierający '{niedomkniety}'";
            }

            Console.WriteLine();
            if (pozycjaBledu == -1)
            {
                Console.WriteLine("Wyrażenie jest POPRAWNE – wszystkie nawiasy są prawidłowo sparowane.");
            }
            else
            {
                Console.WriteLine($"BŁĄD na pozycji {pozycjaBledu + 1} (indeks {pozycjaBledu}): {opisBledu}.");
                Console.WriteLine(wyrazenie);
                Console.WriteLine(new string(' ', pozycjaBledu) + "^");
            }
        }

        private static bool CzyPasuja(char otwierajacy, char zamykajacy)
        {
            return (otwierajacy == '(' && zamykajacy == ')') ||
                   (otwierajacy == '[' && zamykajacy == ']') ||
                   (otwierajacy == '{' && zamykajacy == '}');
        }
    }
}
