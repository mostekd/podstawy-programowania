/*
 * Polecenie 3. Formatowanie liczb
 *
 * Zadeklaruj zmienne: double cena = 1234.5678; double rabat = 0.075; int ilosc = 7;.
 * Wyświetl: cenę z dwoma miejscami po przecinku, cenę jako kwotę w złotych (format C),
 * rabat w procentach, ilość dopełnioną zerami do 4 cyfr oraz wartość zamówienia
 * cena * ilosc * (1 - rabat) w polu o szerokości 15 znaków wyrównaną do prawej.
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

            double cena = 1234.5678;
            double rabat = 0.075;
            int ilosc = 7;

            double wartoscZamowienia = cena * ilosc * (1.0 - rabat);

            Console.WriteLine($"Cena (F2):                {cena:F2}");
            Console.WriteLine($"Cena (waluta - C):        {cena:C}");
            Console.WriteLine($"Rabat (procenty - P1):    {rabat:P1}");
            Console.WriteLine($"Ilość (4 cyfry - D4):     {ilosc:D4}");
            Console.WriteLine($"Wartość zamówienia (F2):  |{wartoscZamowienia,15:F2}|");
            Console.WriteLine($"Wartość zamówienia (C):   |{wartoscZamowienia,15:C}|");
        }
    }
}
