/*
 * Polecenie 5. Pole i obwód prostokąta
 *
 * Napisz program, który wczytuje długości boków prostokąta a i b (liczby rzeczywiste),
 * a następnie wyświetla pole, obwód i długość przekątnej z dokładnością do 3 miejsc po przecinku.
 * Komunikaty powinny informować użytkownika, co ma wpisać.
 * Przetestuj program dla danych z przecinkiem (2,5) i z kropką (2.5). Co się dzieje i dlaczego?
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

            /*
             * Wyjaśnienie zachowania przecinka i kropki w polskim systemie Windows (pl-PL):
             * Metody double.Parse i double.TryParse domyślnie używają bieżącej kultury systemu.
             * W kulturze pl-PL separatorem dziesiętnym jest przecinek (np. "2,5" -> 2.5),
             * natomiast kropka w "2.5" jest ignorowana jako separator grup lub powoduje błąd formatu.
             */

            double a;
            while (true)
            {
                Console.Write("Podaj długość pierwszego boku prostokąta a (np. 2,5): ");
                string? wejscie = Console.ReadLine();
                if (wejscie is null)
                {
                    return;
                }

                if (double.TryParse(wejscie, out a) && a > 0)
                {
                    break;
                }

                Console.WriteLine("Błąd! Podaj dodatnią liczbę rzeczywistą (w polskiej wersji Windows użyj przecinka).");
            }

            double b;
            while (true)
            {
                Console.Write("Podaj długość drugiego boku prostokąta b (np. 4,2): ");
                string? wejscie = Console.ReadLine();
                if (wejscie is null)
                {
                    return;
                }

                if (double.TryParse(wejscie, out b) && b > 0)
                {
                    break;
                }

                Console.WriteLine("Błąd! Podaj dodatnią liczbę rzeczywistą.");
            }

            double pole = a * b;
            double obwod = 2.0 * (a + b);
            double przekatna = Math.Sqrt(a * a + b * b);

            Console.WriteLine();
            Console.WriteLine($"Dla prostokąta o bokach a = {a:F3} oraz b = {b:F3}:");
            Console.WriteLine($"Pole:       {pole:F3}");
            Console.WriteLine($"Obwód:      {obwod:F3}");
            Console.WriteLine($"Przekątna:  {przekatna:F3}");
        }
    }
}
