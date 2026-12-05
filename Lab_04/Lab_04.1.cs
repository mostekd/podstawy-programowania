/*
 * Polecenie 1. Notatnik konsolowy
 *
 * Napisz program, który zapisuje do pliku notatki.txt na pulpicie kolejne linie wpisywane przez
 * użytkownika (aż do pustej linii), poprzedzając każdą datą i godziną ([2026-10-04 14:05] treść).
 * Przy następnym uruchomieniu program najpierw wyświetla dotychczasowe notatki, a nowe dopisuje
 * na końcu pliku. Sprawdź zawartość pliku w Notatniku.
 */

using System;
using System.IO;
using System.Text;

namespace Lab04
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            string pulpit = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string sciezkaPliku = Path.Combine(pulpit, "notatki.txt");

            Console.WriteLine("=== NOTATNIK KONSOLOWY ===");
            Console.WriteLine($"Plik notatek: {sciezkaPliku}");
            Console.WriteLine();

            // Wyświetlenie dotychczasowych notatek, jeśli plik już istnieje
            try
            {
                if (File.Exists(sciezkaPliku))
                {
                    string[] istniejaceLinie = File.ReadAllLines(sciezkaPliku, Encoding.UTF8);
                    if (istniejaceLinie.Length > 0)
                    {
                        Console.WriteLine("--- Dotychczasowe notatki ---");
                        foreach (string linia in istniejaceLinie)
                        {
                            Console.WriteLine(linia);
                        }
                        Console.WriteLine("-----------------------------");
                    }
                    else
                    {
                        Console.WriteLine("(Plik notatek istnieje, ale jest obecnie pusty.)");
                    }
                }
                else
                {
                    Console.WriteLine("(Pierwsze uruchomienie – plik notatki.txt zostanie utworzony po wpisaniu treści.)");
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Brak uprawnień do odczytu pliku: {ex.Message}");
                return;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Błąd odczytu pliku: {ex.Message}");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Wpisuj kolejne notatki (pusty wiersz kończy zapisywanie):");

            int liczbaDodanych = 0;

            try
            {
                // true = tryb dopisywania na końcu pliku (append)
                using (var sw = new StreamWriter(sciezkaPliku, true, Encoding.UTF8))
                {
                    while (true)
                    {
                        Console.Write("> ");
                        string? tresc = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(tresc))
                        {
                            break;
                        }

                        string wpis = $"[{DateTime.Now:yyyy-MM-dd HH:mm}] {tresc.Trim()}";
                        sw.WriteLine(wpis);
                        liczbaDodanych++;
                    }
                }

                Console.WriteLine($"Zapisano nowych notatek: {liczbaDodanych}.");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Brak uprawnień do zapisu pliku: {ex.Message}");
            }
            catch (DirectoryNotFoundException ex)
            {
                Console.WriteLine($"Nie odnaleziono katalogu docelowego: {ex.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Błąd zapisu do pliku: {ex.Message}");
            }
        }
    }
}
