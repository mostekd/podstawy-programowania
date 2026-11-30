/*
 * Polecenie 15. Analiza tekstu
 *
 * Napisz metodę void AnalizujTekst(string tekst), która wyświetla: liczbę znaków (z białymi
 * znakami i bez nich), liczbę słów, liczbę zdań (kończących się ., ! lub ?), najdłuższe słowo,
 * liczbę samogłosek (z polskimi: a, ą, e, ę, i, o, ó, u, y) oraz tekst z wielką literą na początku
 * każdego słowa. Tekst wczytaj z klawiatury.
 */

using System;
using System.Text;

namespace Lab03
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Wpisz tekst do analizy:");
            string? tekst = Console.ReadLine();

            if (tekst is null)
            {
                return;
            }

            Console.WriteLine();
            AnalizujTekst(tekst);
        }

        static void AnalizujTekst(string tekst)
        {
            if (string.IsNullOrWhiteSpace(tekst))
            {
                Console.WriteLine("Podany tekst jest pusty lub zawiera wyłącznie białe znaki.");
                return;
            }

            int znakiZeSpacjami = tekst.Length;
            int znakiBezSpacji = 0;
            int liczbaSamoglosek = 0;
            int liczbaZdan = 0;
            bool poprzedniKoniecZdania = false;

            const string Samogloski = "aąeęioóuyAĄEĘIOÓUY";

            // Budowanie tekstu z wielką literą na początku każdego słowa
            var sbWielkie = new StringBuilder(tekst.Length);
            bool poczatekSlowa = true;

            foreach (char ch in tekst)
            {
                if (!char.IsWhiteSpace(ch))
                {
                    znakiBezSpacji++;
                }

                if (Samogloski.Contains(ch))
                {
                    liczbaSamoglosek++;
                }

                if (ch == '.' || ch == '!' || ch == '?')
                {
                    if (!poprzedniKoniecZdania)
                    {
                        liczbaZdan++;
                        poprzedniKoniecZdania = true;
                    }
                }
                else
                {
                    poprzedniKoniecZdania = false;
                }

                if (char.IsWhiteSpace(ch))
                {
                    poczatekSlowa = true;
                    sbWielkie.Append(ch);
                }
                else if (poczatekSlowa && char.IsLetter(ch))
                {
                    sbWielkie.Append(char.ToUpper(ch));
                    poczatekSlowa = false;
                }
                else
                {
                    sbWielkie.Append(ch);
                    if (char.IsLetterOrDigit(ch))
                    {
                        poczatekSlowa = false;
                    }
                }
            }

            // Podział na słowa i wyszukanie najdłuższego słowa (z pominięciem interpunkcji brzegowej)
            string[] tokeny = tekst.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            string najdluzszeSlowo = string.Empty;

            foreach (string token in tokeny)
            {
                string czysteSlowo = OczyscSlowoZInterpunkcji(token);
                if (czysteSlowo.Length > najdluzszeSlowo.Length)
                {
                    najdluzszeSlowo = czysteSlowo;
                }
            }

            Console.WriteLine("=== Wyniki analizy tekstu ===");
            Console.WriteLine($"Liczba znaków (z białymi):    {znakiZeSpacjami}");
            Console.WriteLine($"Liczba znaków (bez białych):  {znakiBezSpacji}");
            Console.WriteLine($"Liczba słów:                  {tokeny.Length}");
            Console.WriteLine($"Liczba zdań:                  {liczbaZdan}");
            Console.WriteLine($"Najdłuższe słowo:             \"{(najdluzszeSlowo.Length > 0 ? najdluzszeSlowo : "(brak)")}\"");
            Console.WriteLine($"Liczba samogłosek:            {liczbaSamoglosek}");
            Console.WriteLine($"Tekst z wielkimi literami:    {sbWielkie}");
        }

        private static string OczyscSlowoZInterpunkcji(string token)
        {
            int start = 0;
            int koniec = token.Length - 1;

            while (start <= koniec && char.IsPunctuation(token[start])) start++;
            while (koniec >= start && char.IsPunctuation(token[koniec])) koniec--;

            return start <= koniec ? token.Substring(start, koniec - start + 1) : string.Empty;
        }
    }
}
