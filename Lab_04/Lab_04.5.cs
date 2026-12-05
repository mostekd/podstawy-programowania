/*
 * Polecenie 5. Klasa Temperatura
 *
 * Zdefiniuj klasę Temperatura z prywatnym polem celsjusz i publiczną właściwością Celsjusz,
 * której sekcja set zgłasza ArgumentOutOfRangeException dla wartości poniżej −273,15 °C.
 * Dodaj właściwości obliczane Fahrenheit i Kelwin (z możliwością odczytu i zapisu – przeliczają
 * wartość na skalę Celsjusza), konstruktor oraz przesłoniętą metodę ToString() zwracającą np. "22,0 °C".
 * Napisz program z poleceniami get, set, getf, setf, exit (instrukcja 9, zadania 5–8).
 * Użyj pracy krokowej, aby sprawdzić, kiedy wykonywana jest sekcja get, a kiedy set.
 */

using System;
using System.Text;

namespace Lab04
{
    class Temperatura
    {
        public const double ZeroAbsolutneC = -273.15;
        private double celsjusz;

        public double Celsjusz
        {
            get { return celsjusz; }
            set
            {
                if (value < ZeroAbsolutneC)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(value),
                        $"Temperatura nie może być niższa niż zero absolutne ({ZeroAbsolutneC} °C).");
                }
                celsjusz = value;
            }
        }

        public double Fahrenheit
        {
            get { return Celsjusz * 9.0 / 5.0 + 32.0; }
            set { Celsjusz = (value - 32.0) * 5.0 / 9.0; }
        }

        public double Kelwin
        {
            get { return Celsjusz + 273.15; }
            set { Celsjusz = value - 273.15; }
        }

        public Temperatura(double celsjusz = 22.0)
        {
            Celsjusz = celsjusz;
        }

        public override string ToString() => $"{Celsjusz:F1} °C";
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Temperatura temp = new Temperatura(22.0);
            Console.WriteLine($"=== STEROWNIK TEMPERATURY (stan początkowy: {temp}) ===");
            Console.WriteLine("Dostępne polecenia: get, set [C], getf, setf [F], getk, setk [K], exit");

            while (true)
            {
                Console.Write("\nPolecenie> ");
                string? wejscie = Console.ReadLine();
                if (wejscie is null)
                {
                    break;
                }

                string[] czesci = wejscie.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (czesci.Length == 0)
                {
                    continue;
                }

                string komenda = czesci[0].ToLowerInvariant();
                if (komenda == "exit")
                {
                    break;
                }

                try
                {
                    switch (komenda)
                    {
                        case "get":
                            Console.WriteLine($"Temperatura: {temp} (Celsjusz = {temp.Celsjusz:F2} °C)");
                            break;

                        case "set":
                            if (TryPobierzWartosc(czesci, "Podaj temperaturę w °C: ", out double nowaC))
                            {
                                temp.Celsjusz = nowaC;
                                Console.WriteLine($"Ustawiono: {temp}");
                            }
                            break;

                        case "getf":
                            Console.WriteLine($"Temperatura w skali Fahrenheita: {temp.Fahrenheit:F2} °F");
                            break;

                        case "setf":
                            if (TryPobierzWartosc(czesci, "Podaj temperaturę w °F: ", out double nowaF))
                            {
                                temp.Fahrenheit = nowaF;
                                Console.WriteLine($"Ustawiono: {temp} ({temp.Fahrenheit:F2} °F)");
                            }
                            break;

                        case "getk":
                            Console.WriteLine($"Temperatura w skali Kelwina: {temp.Kelwin:F2} K");
                            break;

                        case "setk":
                            if (TryPobierzWartosc(czesci, "Podaj temperaturę w K: ", out double nowaK))
                            {
                                temp.Kelwin = nowaK;
                                Console.WriteLine($"Ustawiono: {temp} ({temp.Kelwin:F2} K)");
                            }
                            break;

                        default:
                            Console.WriteLine("Nieznane polecenie. Użyj: get, set, getf, setf, getk, setk lub exit.");
                            break;
                    }
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine($"Błąd zakresu: {ex.Message}");
                }
            }

            Console.WriteLine("Zakończono program Temperatura.");
        }

        private static bool TryPobierzWartosc(string[] czesci, string komunikat, out double wartosc)
        {
            string? tekstLiczby;
            if (czesci.Length >= 2)
            {
                tekstLiczby = czesci[1];
            }
            else
            {
                Console.Write(komunikat);
                tekstLiczby = Console.ReadLine();
            }

            if (tekstLiczby is null)
            {
                wartosc = 0;
                return false;
            }

            if (!double.TryParse(tekstLiczby, out wartosc))
            {
                Console.WriteLine("Błąd: podana wartość nie jest liczbą rzeczywistą.");
                return false;
            }

            return true;
        }
    }
}
