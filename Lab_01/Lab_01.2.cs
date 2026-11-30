/*
 * Polecenie 2. Wizytówka w konsoli
 *
 * Napisz program wyświetlający „wizytówkę” w ramce z gwiazdek: imię i nazwisko,
 * kierunek studiów, numer albumu i adres e-mail. Każda linia ramki ma mieć tę samą długość
 * – użyj wyrównania w polu o stałej szerokości (np. {tekst,-30}).
 * Zmień kolor napisów nagłówka za pomocą Console.ForegroundColor = ConsoleColor.Cyan;
 * i przywróć domyślny przez Console.ResetColor();.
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

            // Przykładowe dane studenta (zgodne ze wzorem w instrukcji)
            const string imieNazwisko = "Dawid Mostowski";
            const string kierunek = "Informatyka, I rok";
            const string numerAlbumu = "nr albumu: 23659";
            const string adresEmail = "23659@ahns.pl";

            // Szerokość wnętrza ramki to 30 znaków; z "* " i " *" cała linia ma 34 znaki
            string ramkaPozioma = new string('*', 34);

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Wizytówka studenta:");
            Console.WriteLine(ramkaPozioma);
            Console.WriteLine($"* {imieNazwisko,-30} *");
            Console.ResetColor();

            Console.WriteLine($"* {kierunek,-30} *");
            Console.WriteLine($"* {numerAlbumu,-30} *");
            Console.WriteLine($"* {adresEmail,-30} *");
            Console.WriteLine(ramkaPozioma);
        }
    }
}
