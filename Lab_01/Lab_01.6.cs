/*
 * Polecenie 6. Kalkulator BMI z walidacją
 *
 * Program wczytuje masę ciała [kg] i wzrost [cm], oblicza wskaźnik BMI = masa / wzrost²
 * (wzrost w metrach!) i wyświetla wynik z jednym miejscem po przecinku.
 * Do wczytywania użyj double.TryParse. Jeżeli którakolwiek wartość jest niepoprawna lub niedodatnia,
 * program wyświetla komunikat o błędzie i kończy działanie (instrukcja return; w Main).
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

            Console.Write("Podaj masę ciała [kg]: ");
            if (!double.TryParse(Console.ReadLine(), out double masaKg) || masaKg <= 0)
            {
                Console.WriteLine("Błąd: masa ciała musi być dodatnią liczbą rzeczywistą.");
                return;
            }

            Console.Write("Podaj wzrost [cm]: ");
            if (!double.TryParse(Console.ReadLine(), out double wzrostCm) || wzrostCm <= 0)
            {
                Console.WriteLine("Błąd: wzrost musi być dodatnią liczbą rzeczywistą.");
                return;
            }

            double wzrostMetry = wzrostCm / 100.0;
            double bmi = masaKg / (wzrostMetry * wzrostMetry);

            Console.WriteLine($"Wskaźnik BMI wynosi: {bmi:F1}");
        }
    }
}
