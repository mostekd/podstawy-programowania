/*
 * Polecenie 6. Konto bankowe
 *
 * Zaprojektuj klasę KontoBankowe: numer (tylko do odczytu, nadawany automatycznie z licznika
 * statycznego), właściciel, saldo (decimal, z prywatnym set), lista operacji (krotki: data, kwota, opis).
 * Metody: Wplac(decimal), Wyplac(decimal) (zwraca bool – brak środków),
 * Przelew(KontoBankowe cel, decimal kwota), WyswietlHistorie().
 * Utwórz trzy konta, wykonaj kilka operacji i wyświetl stan wszystkich kont.
 * Zastanów się: dlaczego właściwość Saldo nie powinna mieć publicznej sekcji set?
 */

using System;
using System.Collections.Generic;
using System.Text;

namespace Lab04
{
    class KontoBankowe
    {
        private static int nastepnyNumer = 1001;

        private string wlasciciel = string.Empty;
        private readonly List<(DateTime Data, decimal Kwota, string Opis)> operacje =
            new List<(DateTime Data, decimal Kwota, string Opis)>();

        public int Numer { get; }

        public string Wlasciciel
        {
            get { return wlasciciel; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Nazwa właściciela nie może być pusta.");
                }
                wlasciciel = value.Trim();
            }
        }

        // Prywatny set chroni saldo przed bezpośrednią, niekontrolowaną modyfikacją spoza klasy
        public decimal Saldo { get; private set; }

        public KontoBankowe(string wlasciciel, decimal saldoPoczatkowe = 0m)
        {
            if (saldoPoczatkowe < 0m)
            {
                throw new ArgumentOutOfRangeException(nameof(saldoPoczatkowe), "Saldo początkowe nie może być ujemne.");
            }

            Numer = nastepnyNumer++;
            Wlasciciel = wlasciciel;
            Saldo = saldoPoczatkowe;

            if (saldoPoczatkowe > 0m)
            {
                operacje.Add((DateTime.Now, saldoPoczatkowe, "Otwarcie konta (wpłata początkowa)"));
            }
        }

        public void Wplac(decimal kwota)
        {
            if (kwota <= 0m)
            {
                throw new ArgumentOutOfRangeException(nameof(kwota), "Kwota wpłaty musi być dodatnia.");
            }

            Saldo += kwota;
            operacje.Add((DateTime.Now, kwota, "Wpłata gotówkowa"));
        }

        public bool Wyplac(decimal kwota)
        {
            if (kwota <= 0m || kwota > Saldo)
            {
                return false;
            }

            Saldo -= kwota;
            operacje.Add((DateTime.Now, -kwota, "Wypłata środków"));
            return true;
        }

        public bool Przelew(KontoBankowe cel, decimal kwota)
        {
            if (cel is null)
            {
                throw new ArgumentNullException(nameof(cel), "Konto docelowe nie może być puste.");
            }
            if (ReferenceEquals(this, cel) || kwota <= 0m || kwota > Saldo)
            {
                return false;
            }

            Saldo -= kwota;
            operacje.Add((DateTime.Now, -kwota, $"Przelew wychodzący na konto #{cel.Numer} ({cel.Wlasciciel})"));

            cel.Saldo += kwota;
            cel.operacje.Add((DateTime.Now, kwota, $"Przelew przychodzący z konta #{Numer} ({Wlasciciel})"));

            return true;
        }

        public void WyswietlHistorie()
        {
            Console.WriteLine($"Historia operacji konta #{Numer} ({Wlasciciel}) – bieżące saldo: {Saldo:C}");
            if (operacje.Count == 0)
            {
                Console.WriteLine("  (brak operacji)");
                return;
            }

            foreach (var (data, kwota, opis) in operacje)
            {
                string znak = kwota >= 0 ? "+" : "";
                Console.WriteLine($"  {data:yyyy-MM-dd HH:mm:ss} | {znak}{kwota,10:C} | {opis}");
            }
        }

        public override string ToString() => $"Konto #{Numer,-5} | {Wlasciciel,-20} | Saldo: {Saldo,10:C}";
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            KontoBankowe k1 = new KontoBankowe("Anna Nowak", 2500.00m);
            KontoBankowe k2 = new KontoBankowe("Piotr Wiśniewski", 800.00m);
            KontoBankowe k3 = new KontoBankowe("Maria Kowalczyk");

            k1.Wplac(500.00m);
            bool wyplataUdana = k2.Wyplac(300.00m);
            bool wyplataNieudana = k2.Wyplac(5000.00m);
            bool przelew1 = k1.Przelew(k3, 1200.00m);
            bool przelew2 = k2.Przelew(k3, 250.00m);

            Console.WriteLine("=== Wyniki operacji ===");
            Console.WriteLine($"Wypłata 300 zł z konta #{k2.Numer}:   {(wyplataUdana ? "udana" : "odrzucona")}");
            Console.WriteLine($"Wypłata 5000 zł z konta #{k2.Numer}:  {(wyplataNieudana ? "udana" : "odrzucona (brak środków)")}");
            Console.WriteLine($"Przelew 1200 zł #{k1.Numer} -> #{k3.Numer}: {(przelew1 ? "zrealizowany" : "odrzucony")}");
            Console.WriteLine($"Przelew 250 zł #{k2.Numer} -> #{k3.Numer}:  {(przelew2 ? "zrealizowany" : "odrzucony")}");

            Console.WriteLine();
            Console.WriteLine("=== Stan wszystkich kont ===");
            Console.WriteLine(k1);
            Console.WriteLine(k2);
            Console.WriteLine(k3);

            Console.WriteLine();
            k1.WyswietlHistorie();
            Console.WriteLine();
            k2.WyswietlHistorie();
            Console.WriteLine();
            k3.WyswietlHistorie();

            Console.WriteLine();
            Console.WriteLine("Dlaczego właściwość Saldo nie powinna mieć publicznej sekcji set?");
            Console.WriteLine("Ponieważ naruszałoby to enkapsulację – kod zewnętrzny mógłby dowolnie nadpisać saldo");
            Console.WriteLine("(np. ustawić wartość ujemną) z pominięciem walidacji oraz rejestracji operacji w historii.");
        }
    }
}
