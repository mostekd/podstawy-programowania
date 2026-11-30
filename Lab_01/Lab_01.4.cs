/*
 * Polecenie 4. Śledzenie programu w debugerze
 *
 * Przepisz do metody Main fragment z listingu 1.9 (operatory – część 2 instrukcji).
 * Ustaw punkt przerwania w pierwszej linii i wykonaj program krokowo (F10).
 * Po każdym kroku zapisz w zeszycie wartości zmiennych licznik, n, p1, p2 widoczne w oknie Locals.
 * Wyjaśnij różnicę między n++ i ++n na podstawie zaobserwowanych wartości.
 * Następnie wklej do programu kod z listingu 1.4 (błędy). Odczytaj komunikaty z listy błędów
 * i popraw kolejno wszystkie błędy.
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

            // --- Część A: Fragment z Listingu 1.9 ---
            int licznik = 5;
            Console.WriteLine($"Start: licznik = {licznik}");

            licznik++;        // 6 (inkrementacja)
            Console.WriteLine($"Po licznik++: licznik = {licznik}");

            licznik += 10;    // 16 (to samo co licznik = licznik + 10)
            Console.WriteLine($"Po licznik += 10: licznik = {licznik}");

            licznik %= 7;     // 2 (reszta z dzielenia przez 7)
            Console.WriteLine($"Po licznik %= 7: licznik = {licznik}");

            int n = 5;
            int p1 = n++;     // postinkrementacja: najpierw przypisuje 5 do p1, potem zwiększa n do 6
            Console.WriteLine($"Po p1 = n++: p1 = {p1}, n = {n}");

            int p2 = ++n;     // preinkrementacja: najpierw zwiększa n do 7, potem przypisuje 7 do p2
            Console.WriteLine($"Po p2 = ++n: p2 = {p2}, n = {n}");

            int wiek = 19;
            bool student = true;
            bool znizka = (wiek < 26 && student) || wiek >= 65;
            bool nieparzysta = !(n % 2 == 0);
            Console.WriteLine($"Wynik końcowy (Listing 1.9): {licznik} {p1} {p2} {znizka} {nieparzysta}");

            Console.WriteLine();
            Console.WriteLine("Wyjaśnienie różnicy między n++ i ++n:");
            Console.WriteLine("- n++ (postinkrementacja) zwraca starą wartość zmiennej i dopiero po tym zwiększa ją o 1.");
            Console.WriteLine("- ++n (preinkrementacja) najpierw zwiększa zmienną o 1, a następnie zwraca nową wartość.");

            // --- Część B: Poprawiony kod z Listingu 1.4 ---
            Console.WriteLine();
            Console.WriteLine("=== Poprawiony kod z Listingu 1.4 ===");

            int x = 5;                  // Poprawka CS1002: dodano brakujący średnik ';'
            int y = 10;                 // Poprawka CS0103: zadeklarowano brakującą zmienną 'y'
            Console.WriteLine($"y = {y}");

            int z = 10;                 // Poprawka CS0029: zamiast napisu "10" przypisano liczbę całkowitą 10
            int w = 42;                 // Poprawka CS0165: zainicjalizowano zmienną 'w' przed odczytem
            Console.WriteLine($"z = {z}, w = {w}");

            if (x > 3)                  // Poprawka CS0642: usunięto błędny średnik po warunku if
            {
                Console.WriteLine("Ten blok wykona się tylko wtedy, gdy x > 3.");
            }
        }
    }
}
