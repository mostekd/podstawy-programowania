/*
 * Polecenie 9. Przepełnienie i precyzja – eksperyment
 *
 * Oblicz silnię liczb od 10 do 25, kolejno dla zmiennej typu int, long, double i decimal
 * (możesz po prostu mnożyć w kolejnych liniach lub użyć pętli for, jeśli już ją znasz).
 * Od której wartości n wyniki typu int i long stają się błędne?
 * Umieść obliczenia w bloku checked { } i zaobserwuj zachowanie programu.
 * Zsumuj dziesięć razy wartość 0,1 w zmiennej double i w zmiennej decimal.
 * Wyświetl wynik z 17 miejscami po przecinku (F17) i porównaj z wartością 1.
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

            // Część 1: Silnia dla n od 10 do 25 w typach int, long, double i decimal (domyślny kontekst unchecked)
            int silniaInt = 1;
            long silniaLong = 1;
            double silniaDouble = 1.0;
            decimal silniaDecimal = 1m;

            for (int i = 1; i < 10; i++)
            {
                silniaInt *= i;
                silniaLong *= i;
                silniaDouble *= i;
                silniaDecimal *= i;
            }

            Console.WriteLine("Silnia dla n od 10 do 25 (kontekst domyślny - bez checked):");
            Console.WriteLine($"{"n",3} {"int",15} {"long",23} {"double",22} {"decimal",30}");
            Console.WriteLine(new string('-', 97));

            for (int n = 10; n <= 25; n++)
            {
                silniaInt *= n;
                silniaLong *= n;
                silniaDouble *= n;
                silniaDecimal *= n;

                Console.WriteLine($"{n,3} {silniaInt,15} {silniaLong,23} {silniaDouble,22:E6} {silniaDecimal,30:N0}");
            }

            Console.WriteLine();
            Console.WriteLine("Wnioski dotyczące przepełnienia (porównując z poprawnym typem decimal):");
            Console.WriteLine("- Typ int (Int32, zakres do ok. 2,14 mld) daje błędny wynik od n = 13.");
            Console.WriteLine("- Typ long (Int64, zakres do ok. 9,22e18) daje błędny wynik od n = 21.");
            Console.WriteLine("- Typ double mieści rząd wielkości, ale ma tylko ~15-16 cyfr znaczących (utrata precyzji).");

            // Część 2: Obliczenia w bloku checked { }
            Console.WriteLine();
            Console.WriteLine("Test z blokiem checked { }:");

            try
            {
                checked
                {
                    int testInt = 1;
                    for (int n = 1; n <= 25; n++)
                    {
                        testInt *= n;
                    }
                }
            }
            catch (OverflowException)
            {
                Console.WriteLine("Blok checked dla int zgłosił OverflowException (przekroczenie zakresu dla n = 13).");
            }

            try
            {
                checked
                {
                    long testLong = 1;
                    for (int n = 1; n <= 25; n++)
                    {
                        testLong *= n;
                    }
                }
            }
            catch (OverflowException)
            {
                Console.WriteLine("Blok checked dla long zgłosił OverflowException (przekroczenie zakresu dla n = 21).");
            }

            // Część 3: Sumowanie 10 razy 0,1 w double i decimal
            Console.WriteLine();
            Console.WriteLine("Sumowanie 10 x 0,1:");
            double sumaDouble = 0.0;
            decimal sumaDecimal = 0m;

            for (int i = 0; i < 10; i++)
            {
                sumaDouble += 0.1;
                sumaDecimal += 0.1m;
            }

            Console.WriteLine($"double : {sumaDouble:F17} | sumaDouble == 1.0  -> {sumaDouble == 1.0}");
            Console.WriteLine($"decimal: {sumaDecimal:F17} | sumaDecimal == 1m -> {sumaDecimal == 1m}");
        }
    }
}
