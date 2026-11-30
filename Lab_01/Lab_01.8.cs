/*
 * Polecenie 8. Obliczanie wyrażenia i stałe
 *
 * Zdefiniuj stałą const double G = 6.674e-11; (stała grawitacji) i oblicz siłę przyciągania
 * między Ziemią (5,972·10^24 kg) i Księżycem (7,348·10^22 kg) odległymi o 384 400 km
 * ze wzoru F = G·m1·m2 / r². Wynik wyświetl w notacji naukowej (format E3).
 * Oblicz i wyświetl z dokładnością do 4 miejsc wartość wyrażenia (√5 + 1) / 2 (złoty podział).
 * Sprawdź, czy wynik podniesiony do kwadratu jest równy wynikowi powiększonemu o 1
 * – porównaj wartości „z tolerancją”.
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

            // Część 1: Prawo powszechnego ciążenia
            const double G = 6.674e-11;           // m^3 / (kg * s^2)
            const double MasaZiemi = 5.972e24;    // kg
            const double MasaKsiezyca = 7.348e22; // kg
            const double OdlegloscKm = 384_400.0; // km
            const double OdlegloscMetry = OdlegloscKm * 1000.0; // przeliczenie km na metry

            double sila = G * MasaZiemi * MasaKsiezyca / (OdlegloscMetry * OdlegloscMetry);
            Console.WriteLine($"Siła przyciągania między Ziemią a Księżycem: {sila:E3} N");

            // Część 2: Złoty podział (phi)
            const double Tolerancja = 1e-9;
            double phi = (Math.Sqrt(5.0) + 1.0) / 2.0;
            double phiKwadrat = phi * phi;
            double phiPlusJeden = phi + 1.0;
            bool czyRowneZTolerancja = Math.Abs(phiKwadrat - phiPlusJeden) < Tolerancja;

            Console.WriteLine();
            Console.WriteLine($"Złoty podział φ = (√5 + 1) / 2 ≈ {phi:F4}");
            Console.WriteLine($"φ²     = {phiKwadrat:F15}");
            Console.WriteLine($"φ + 1  = {phiPlusJeden:F15}");
            Console.WriteLine($"Czy φ² == φ + 1 z tolerancją {Tolerancja:E0}? {czyRowneZTolerancja}");
        }
    }
}
