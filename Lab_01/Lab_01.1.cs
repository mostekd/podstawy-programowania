/*
 * Polecenie 1. Pierwszy projekt i jego pliki
 *
 * Utwórz projekt aplikacji konsolowej Lab01 (.NET 8, bez instrukcji najwyższego poziomu).
 * Uruchom go klawiszem F5, a następnie Ctrl+F5. Czym różni się zachowanie okna konsoli?
 * Odszukaj na dysku katalog projektu (prawy przycisk na projekcie -> „Otwórz folder w Eksploratorze plików”).
 * Wskaż plik .csproj, plik Program.cs oraz pliki wynikowe w katalogu bin\Debug\net8.0.
 * Uruchom plik .exe bezpośrednio z Eksploratora.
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

            // Minimalny program konsolowy (Listing 1.1) wraz z podsumowaniem obserwacji
            Console.WriteLine("Witaj na laboratorium z Podstaw programowania!");
            Console.WriteLine();
            Console.WriteLine("=== Informacje o projekcie i uruchamianiu (Polecenie 1) ===");
            Console.WriteLine("1. Uruchomienie F5 (z debugerem): po zakończeniu programu okno konsoli");
            Console.WriteLine("   domyślnie może się zamknąć (jeśli brak zatrzymania np. Console.ReadKey).");
            Console.WriteLine("2. Uruchomienie Ctrl+F5 (bez debugera): środowisko automatycznie");
            Console.WriteLine("   zatrzymuje okno konsoli po zakończeniu programu.");
            Console.WriteLine("3. Struktura katalogu projektu:");
            Console.WriteLine("   - plik *.csproj   : konfiguracja projektu i docelowa platforma (.NET 8)");
            Console.WriteLine("   - plik Program.cs : kod źródłowy aplikacji w języku C#");
            Console.WriteLine(@"   - bin\Debug\net8.0\*.dll : skompilowany kod pośredni IL");
            Console.WriteLine(@"   - bin\Debug\net8.0\*.exe : program uruchamiający dla systemu Windows");
            Console.WriteLine();
            Console.WriteLine("Naciśnij dowolny klawisz, aby zakończyć...");

            // Zabezpieczenie na wypadek przekierowanego strumienia wejścia
            if (!Console.IsInputRedirected)
            {
                Console.ReadKey(true);
            }
        }
    }
}
