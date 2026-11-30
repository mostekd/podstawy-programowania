/*
 * Polecenie 14. Wskaźniki w praktyce
 *
 * W kontekście unsafe napisz kod, który za pomocą wskaźnika i pętli for oblicza sumę elementów
 * tablicy int[], a następnie odwraca tablicę „w miejscu”, użyając dwóch wskaźników poruszających się
 * od początku i od końca. Dlaczego bez instrukcji fixed kompilator nie pozwala pobrać adresu
 * elementu tablicy?
 *
 * UWAGA KOMPILACYJNA:
 * Kod wykorzystuje blok unsafe. W pliku projektu (.csproj) należy dodać:
 * <AllowUnsafeBlocks>true</AllowUnsafeBlocks>
 * lub podczas kompilacji csc przekazać przełącznik -unsafe.
 */

using System;
using System.Text;

namespace Lab02
{
    class Program
    {
        static unsafe void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            int[] tablica = { 5, 12, 8, 3, 19, 7, 21 };
            Console.WriteLine("Tablica początkowa: " + string.Join(" ", tablica));

            if (tablica.Length > 0)
            {
                fixed (int* poczatek = tablica)
                {
                    // 1. Obliczenie sumy elementów za pomocą wskaźnika i pętli for
                    int suma = 0;
                    int* wskaznik = poczatek;
                    for (int i = 0; i < tablica.Length; i++)
                    {
                        suma += *(wskaznik + i);
                    }
                    Console.WriteLine($"Suma elementów (przez wskaźnik): {suma}");

                    // 2. Odwrócenie tablicy "w miejscu" za pomocą dwóch wskaźników
                    int* lewy = poczatek;
                    int* prawy = poczatek + tablica.Length - 1;

                    while (lewy < prawy)
                    {
                        int temp = *lewy;
                        *lewy = *prawy;
                        *prawy = temp;

                        lewy++;
                        prawy--;
                    }
                }
            }

            Console.WriteLine("Tablica odwrócona:  " + string.Join(" ", tablica));
            Console.WriteLine();
            Console.WriteLine("Wyjaśnienie znaczenia instrukcji fixed:");
            Console.WriteLine("Tablica jest obiektem zarządzanym na stercie (heap), który moduł odśmiecania");
            Console.WriteLine("pamięci (GC) może przemieszczać podczas kompaktowania pamięci. Instrukcja fixed");
            Console.WriteLine("tymczasowo „przypina” tablicę w jednym miejscu, gwarantując stałość jej adresu.");
        }
    }
}
