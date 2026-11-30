/*
 * Polecenie 11. Dni tygodnia i typ wyliczeniowy
 *
 * Zdefiniuj enum DzienTygodnia. Program wczytuje numer dnia (1–7), zamienia go na wartość typu
 * wyliczeniowego i za pomocą wyrażenia switch wyświetla informację: „dzień roboczy”,
 * „sobota – zajęcia niestacjonarne” lub „niedziela – zajęcia niestacjonarne”.
 * Dla numeru spoza zakresu wyświetl komunikat o błędzie (użyj Enum.IsDefined).
 */

using System;
using System.Text;

namespace Lab01
{
    enum DzienTygodnia
    {
        Poniedzialek = 1,
        Wtorek,
        Sroda,
        Czwartek,
        Piatek,
        Sobota,
        Niedziela
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.Write("Podaj numer dnia tygodnia (1–7): ");
            if (!int.TryParse(Console.ReadLine(), out int numer) || !Enum.IsDefined(typeof(DzienTygodnia), numer))
            {
                Console.WriteLine("Błąd: podaj liczbę całkowitą z zakresu od 1 do 7.");
                return;
            }

            DzienTygodnia dzien = (DzienTygodnia)numer;

            string opis = dzien switch
            {
                DzienTygodnia.Sobota => "sobota – zajęcia niestacjonarne",
                DzienTygodnia.Niedziela => "niedziela – zajęcia niestacjonarne",
                _ => "dzień roboczy"
            };

            Console.WriteLine($"{dzien}: {opis}");
        }
    }
}
