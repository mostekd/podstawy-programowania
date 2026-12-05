/*
 * Polecenie 10. Rozbudowa garażu
 *
 * Do przykładu z listingu 4.6 dodaj klasę Ciezarowka (ładowność; koszt przeglądu zależny od ładowności)
 * oraz metodę bool CzyWymagaSerwisu() w klasie bazowej (np. co 15 000 km – dodaj pole
 * „przebieg przy ostatnim serwisie”). Zapisz cały garaż do pliku CSV za pomocą interfejsu IZapisywalny
 * i napisz metodę odczytu, która na podstawie pierwszego pola tworzy obiekt właściwej klasy.
 */

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Lab04
{
    interface IZapisywalny
    {
        string DoCsv();
    }

    abstract class Pojazd : IZapisywalny
    {
        public const int InterwalSerwisowyKm = 15_000;

        public string Marka { get; }
        public int Rocznik { get; }
        public int Przebieg { get; protected set; }
        public int PrzebiegPrzyOstatnimSerwisie { get; protected set; }

        protected Pojazd(string marka, int rocznik, int przebieg, int przebiegPrzyOstatnimSerwisie)
        {
            if (string.IsNullOrWhiteSpace(marka))
                throw new ArgumentException("Marka pojazdu nie może być pusta.", nameof(marka));
            if (przebieg < 0 || przebiegPrzyOstatnimSerwisie < 0 || przebiegPrzyOstatnimSerwisie > przebieg)
                throw new ArgumentOutOfRangeException(nameof(przebieg), "Niepoprawny przebieg pojazdu lub serwisu.");

            Marka = marka.Trim();
            Rocznik = rocznik;
            Przebieg = przebieg;
            PrzebiegPrzyOstatnimSerwisie = przebiegPrzyOstatnimSerwisie;
        }

        public void Jedz(int km)
        {
            if (km <= 0) throw new ArgumentOutOfRangeException(nameof(km), "Liczba kilometrów musi być dodatnia.");
            Przebieg += km;
        }

        public bool CzyWymagaSerwisu() => (Przebieg - PrzebiegPrzyOstatnimSerwisie) >= InterwalSerwisowyKm;

        public void WykonajSerwis()
        {
            PrzebiegPrzyOstatnimSerwisie = Przebieg;
        }

        public abstract decimal KosztPrzegladu();

        public virtual string Opis()
        {
            string serwis = CzyWymagaSerwisu() ? " [WYMAGA SERWISU]" : " [serwis OK]";
            return $"{GetType().Name,-11} {Marka,-12} {Rocznik} {Przebieg,8} km (serwis: {PrzebiegPrzyOstatnimSerwisie,7} km){serwis}";
        }

        public virtual string DoCsv() =>
            $"{GetType().Name};{Marka};{Rocznik};{Przebieg};{PrzebiegPrzyOstatnimSerwisie}";
    }

    class Samochod : Pojazd
    {
        public int LiczbaDrzwi { get; }

        public Samochod(string marka, int rocznik, int przebieg, int przebiegSerwisu, int drzwi)
            : base(marka, rocznik, przebieg, przebiegSerwisu)
        {
            LiczbaDrzwi = drzwi;
        }

        public override decimal KosztPrzegladu() => 149m;
        public override string Opis() => base.Opis() + $" | drzwi: {LiczbaDrzwi}";
        public override string DoCsv() => base.DoCsv() + $";{LiczbaDrzwi}";
    }

    class Motocykl : Pojazd
    {
        public int Pojemnosc { get; }

        public Motocykl(string marka, int rocznik, int przebieg, int przebiegSerwisu, int pojemnosc)
            : base(marka, rocznik, przebieg, przebiegSerwisu)
        {
            Pojemnosc = pojemnosc;
        }

        public override decimal KosztPrzegladu() => 62m;
        public override string Opis() => base.Opis() + $" | {Pojemnosc} cm3";
        public override string DoCsv() => base.DoCsv() + $";{Pojemnosc}";
    }

    class Ciezarowka : Pojazd
    {
        public double LadownoscTon { get; }

        public Ciezarowka(string marka, int rocznik, int przebieg, int przebiegSerwisu, double ladownoscTon)
            : base(marka, rocznik, przebieg, przebiegSerwisu)
        {
            if (ladownoscTon <= 0)
                throw new ArgumentOutOfRangeException(nameof(ladownoscTon), "Ładowność musi być dodatnia.");
            LadownoscTon = ladownoscTon;
        }

        // Koszt przeglądu zależny od ładowności (200 zł bazowo + 25 zł za każdą tonę)
        public override decimal KosztPrzegladu() => 200m + (decimal)LadownoscTon * 25m;

        public override string Opis() => base.Opis() + $" | ładowność: {LadownoscTon:F1} t";

        public override string DoCsv() =>
            base.DoCsv() + ";" + LadownoscTon.ToString(CultureInfo.InvariantCulture);
    }

    class Program
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            List<Pojazd> garaz = new List<Pojazd>
            {
                new Samochod("Toyota", 2019, 84_000, 75_000, 5),
                new Motocykl("BMW", 2021, 23_500, 10_000, 1254),
                new Ciezarowka("Volvo", 2018, 320_000, 302_000, 18.5),
                new Ciezarowka("MAN", 2022, 112_000, 108_000, 12.0)
            };

            garaz[1].Jedz(2_000); // BMW przekroczy interwał 15 000 km od ostatniego serwisu

            Console.WriteLine("=== Stan garażu przed zapisem ===");
            decimal lacznyKoszt = 0m;
            foreach (Pojazd p in garaz)
            {
                decimal koszt = p.KosztPrzegladu();
                lacznyKoszt += koszt;
                Console.WriteLine($"{p.Opis()} | przegląd: {koszt:C}");
            }
            Console.WriteLine($"Łączny koszt przeglądów: {lacznyKoszt:C}");

            string sciezkaCsv = Path.Combine(AppContext.BaseDirectory, "garaz.csv");
            ZapiszGaraz(sciezkaCsv, garaz);

            List<Pojazd> odczytanyGaraz = WczytajGaraz(sciezkaCsv);
            Console.WriteLine();
            Console.WriteLine($"=== Garaż odczytany z pliku {Path.GetFileName(sciezkaCsv)} ===");
            foreach (Pojazd p in odczytanyGaraz)
            {
                Console.WriteLine($"{p.Opis()} | przegląd: {p.KosztPrzegladu():C}");
            }
        }

        private static void ZapiszGaraz(string sciezka, IEnumerable<IZapisywalny> obiekty)
        {
            using (var sw = new StreamWriter(sciezka, false, Encoding.UTF8))
            {
                sw.WriteLine("typ;marka;rocznik;przebieg;przebieg_serwisu;parametr");
                foreach (IZapisywalny obiekt in obiekty)
                {
                    sw.WriteLine(obiekt.DoCsv());
                }
            }
        }

        private static List<Pojazd> WczytajGaraz(string sciezka)
        {
            var wynik = new List<Pojazd>();
            if (!File.Exists(sciezka))
            {
                return wynik;
            }

            foreach (string linia in File.ReadLines(sciezka, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(linia) || linia.StartsWith("typ;", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                Pojazd? pojazd = UtworzPojazdZCsv(linia);
                if (pojazd != null)
                {
                    wynik.Add(pojazd);
                }
            }

            return wynik;
        }

        private static Pojazd? UtworzPojazdZCsv(string linia)
        {
            string[] p = linia.Split(';');
            if (p.Length < 6) return null;

            string typ = p[0];
            string marka = p[1];
            if (!int.TryParse(p[2], NumberStyles.Integer, Inv, out int rocznik) ||
                !int.TryParse(p[3], NumberStyles.Integer, Inv, out int przebieg) ||
                !int.TryParse(p[4], NumberStyles.Integer, Inv, out int przebiegSerwisu))
            {
                return null;
            }

            switch (typ)
            {
                case nameof(Samochod):
                    return int.TryParse(p[5], NumberStyles.Integer, Inv, out int drzwi)
                        ? new Samochod(marka, rocznik, przebieg, przebiegSerwisu, drzwi)
                        : null;

                case nameof(Motocykl):
                    return int.TryParse(p[5], NumberStyles.Integer, Inv, out int poj)
                        ? new Motocykl(marka, rocznik, przebieg, przebiegSerwisu, poj)
                        : null;

                case nameof(Ciezarowka):
                    return double.TryParse(p[5], NumberStyles.Float, Inv, out double ladownosc)
                        ? new Ciezarowka(marka, rocznik, przebieg, przebiegSerwisu, ladownosc)
                        : null;

                default:
                    return null;
            }
        }
    }
}
