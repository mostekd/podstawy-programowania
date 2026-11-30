/*
 * Polecenie 17. Ranking studentów z LINQ
 *
 * Przygotuj dwie tablice: string[] nazwiska (8 nazwisk) i int[] punkty (wylosowane 0–100).
 * Utwórz listę krotek (string Nazwisko, int Pkt) i za pomocą LINQ wyświetl: ranking malejący,
 * osoby niezaliczone (< 51 pkt), średnią grupy oraz nazwisko zwycięzcy.
 * Każdą operację wykonaj następnie bez LINQ – pętlą – i porównaj czytelność obu rozwiązań.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lab02
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            string[] nazwiska =
            {
                "Kowalski", "Nowak", "Wiśniewski", "Wójcik",
                "Kowalczyk", "Kamiński", "Lewandowski", "Zielińska"
            };

            int[] punkty = new int[nazwiska.Length];
            for (int i = 0; i < punkty.Length; i++)
            {
                punkty[i] = Random.Shared.Next(0, 101);
            }

            List<(string Nazwisko, int Pkt)> studenci = new List<(string Nazwisko, int Pkt)>();
            for (int i = 0; i < nazwiska.Length; i++)
            {
                studenci.Add((nazwiska[i], punkty[i]));
            }

            // =========================================================================
            // 1. Wersja z wykorzystaniem LINQ
            // =========================================================================
            Console.WriteLine("=== WERSJA Z LINQ ===");

            var rankingLinq = studenci
                .OrderByDescending(s => s.Pkt)
                .ThenBy(s => s.Nazwisko)
                .ToList();

            Console.WriteLine("Ranking malejący:");
            for (int i = 0; i < rankingLinq.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {rankingLinq[i].Nazwisko,-14} {rankingLinq[i].Pkt,3} pkt");
            }

            var niezaliczeniLinq = studenci
                .Where(s => s.Pkt < 51)
                .ToList();

            Console.WriteLine("Osoby niezaliczone (< 51 pkt): " +
                (niezaliczeniLinq.Count > 0
                    ? string.Join(", ", niezaliczeniLinq.Select(s => $"{s.Nazwisko} ({s.Pkt})"))
                    : "(brak)"));

            double sredniaLinq = studenci.Average(s => s.Pkt);
            var zwyciezcaLinq = rankingLinq.First();

            Console.WriteLine($"Średnia grupy: {sredniaLinq:F2} pkt");
            Console.WriteLine($"Zwycięzca:     {zwyciezcaLinq.Nazwisko} ({zwyciezcaLinq.Pkt} pkt)");

            // =========================================================================
            // 2. Wersja bez LINQ (pętle i sortowanie na kopii listy)
            // =========================================================================
            Console.WriteLine();
            Console.WriteLine("=== WERSJA BEZ LINQ (PĘTLE) ===");

            var rankingPetla = new List<(string Nazwisko, int Pkt)>(studenci);
            for (int i = 0; i < rankingPetla.Count - 1; i++)
            {
                for (int j = 0; j < rankingPetla.Count - 1 - i; j++)
                {
                    bool zamien = rankingPetla[j].Pkt < rankingPetla[j + 1].Pkt ||
                                  (rankingPetla[j].Pkt == rankingPetla[j + 1].Pkt &&
                                   string.Compare(rankingPetla[j].Nazwisko, rankingPetla[j + 1].Nazwisko, StringComparison.CurrentCulture) > 0);
                    if (zamien)
                    {
                        (rankingPetla[j], rankingPetla[j + 1]) = (rankingPetla[j + 1], rankingPetla[j]);
                    }
                }
            }

            Console.WriteLine("Ranking malejący:");
            for (int i = 0; i < rankingPetla.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {rankingPetla[i].Nazwisko,-14} {rankingPetla[i].Pkt,3} pkt");
            }

            List<(string Nazwisko, int Pkt)> niezaliczeniPetla = new List<(string Nazwisko, int Pkt)>();
            int sumaPkt = 0;
            (string Nazwisko, int Pkt) zwyciezcaPetla = studenci[0];

            foreach (var s in studenci)
            {
                if (s.Pkt < 51)
                {
                    niezaliczeniPetla.Add(s);
                }

                sumaPkt += s.Pkt;

                if (s.Pkt > zwyciezcaPetla.Pkt ||
                    (s.Pkt == zwyciezcaPetla.Pkt &&
                     string.Compare(s.Nazwisko, zwyciezcaPetla.Nazwisko, StringComparison.CurrentCulture) < 0))
                {
                    zwyciezcaPetla = s;
                }
            }

            Console.Write("Osoby niezaliczone (< 51 pkt): ");
            if (niezaliczeniPetla.Count == 0)
            {
                Console.WriteLine("(brak)");
            }
            else
            {
                for (int i = 0; i < niezaliczeniPetla.Count; i++)
                {
                    if (i > 0) Console.Write(", ");
                    Console.Write($"{niezaliczeniPetla[i].Nazwisko} ({niezaliczeniPetla[i].Pkt})");
                }
                Console.WriteLine();
            }

            double sredniaPetla = (double)sumaPkt / studenci.Count;
            Console.WriteLine($"Średnia grupy: {sredniaPetla:F2} pkt");
            Console.WriteLine($"Zwycięzca:     {zwyciezcaPetla.Nazwisko} ({zwyciezcaPetla.Pkt} pkt)");

            Console.WriteLine();
            Console.WriteLine("Porównanie czytelności:");
            Console.WriteLine("LINQ deklaratywnie wyraża intencję (OrderByDescending, Where, Average) w kilku");
            Console.WriteLine("zwięzłych wierszach, podczas gdy kod imperatywny z pętlami jest dłuższy i bardziej");
            Console.WriteLine("podatny na drobne błędy indeksowania.");
        }
    }
}
