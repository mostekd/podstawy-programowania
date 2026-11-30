/*
 * Polecenie 16. Palindromy i anagramy
 *
 * Napisz metody: bool CzyPalindrom(string s) – ignorującą wielkość liter, spacje i znaki
 * interpunkcyjne („Kobyła ma mały bok.” -> true) oraz bool CzyAnagramy(string a, string b) –
 * sprawdzającą, czy dwa słowa składają się z tych samych liter („kebab” i „babek”).
 * Przetestuj na co najmniej pięciu przykładach.
 */

using System;
using System.Collections.Generic;
using System.Text;

namespace Lab03
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Co najmniej 5 testów dla CzyPalindrom
            string[] testyPalindromow =
            {
                "Kobyła ma mały bok.",
                "A to idiota!",
                "Kajak",
                "Może jutro ta dama da tortu jeżom",
                "Programowanie w C#",
                "Ala ma kota."
            };

            Console.WriteLine("=== Testy metody CzyPalindrom ===");
            foreach (string tekst in testyPalindromow)
            {
                Console.WriteLine($"\"{tekst}\" -> {CzyPalindrom(tekst)}");
            }

            // Co najmniej 5 testów dla CzyAnagramy
            (string A, string B)[] testyAnagramow =
            {
                ("kebab", "babek"),
                ("karton", "kantor"),
                ("Żółć", "łóżć"),
                ("Tom Marvolo Riddle", "I am Lord Voldemort"),
                ("kotek", "tokar"),
                ("program", "gramy")
            };

            Console.WriteLine();
            Console.WriteLine("=== Testy metody CzyAnagramy ===");
            foreach (var (a, b) in testyAnagramow)
            {
                Console.WriteLine($"\"{a}\" i \"{b}\" -> {CzyAnagramy(a, b)}");
            }
        }

        static bool CzyPalindrom(string s)
        {
            if (string.IsNullOrWhiteSpace(s))
            {
                return false;
            }

            var oczyszczony = new StringBuilder(s.Length);
            foreach (char ch in s)
            {
                if (char.IsLetterOrDigit(ch))
                {
                    oczyszczony.Append(char.ToLower(ch));
                }
            }

            if (oczyszczony.Length == 0)
            {
                return false;
            }

            int lewy = 0;
            int prawy = oczyszczony.Length - 1;
            while (lewy < prawy)
            {
                if (oczyszczony[lewy] != oczyszczony[prawy])
                {
                    return false;
                }
                lewy++;
                prawy--;
            }

            return true;
        }

        static bool CzyAnagramy(string a, string b)
        {
            if (string.IsNullOrWhiteSpace(a) || string.IsNullOrWhiteSpace(b))
            {
                return false;
            }

            Dictionary<char, int> licznikA = ZliczLitery(a);
            Dictionary<char, int> licznikB = ZliczLitery(b);

            if (licznikA.Count == 0 || licznikA.Count != licznikB.Count)
            {
                return false;
            }

            foreach (KeyValuePair<char, int> para in licznikA)
            {
                if (!licznikB.TryGetValue(para.Key, out int iloscB) || iloscB != para.Value)
                {
                    return false;
                }
            }

            return true;
        }

        private static Dictionary<char, int> ZliczLitery(string tekst)
        {
            var licznik = new Dictionary<char, int>();
            foreach (char ch in tekst)
            {
                if (!char.IsLetter(ch))
                {
                    continue;
                }

                char mala = char.ToLower(ch);
                if (licznik.ContainsKey(mala))
                {
                    licznik[mala]++;
                }
                else
                {
                    licznik[mala] = 1;
                }
            }
            return licznik;
        }
    }
}
