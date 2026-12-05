/*
 * Polecenie 8. Klasa Ulamek
 *
 * Zaprojektuj klasę (lub strukturę – uzasadnij wybór) Ulamek z licznikiem i mianownikiem,
 * automatycznym skracaniem w konstruktorze (NWD z ćwiczenia 3), kontrolą mianownika != 0
 * oraz metodami Dodaj, Odejmij, Pomnoz, Podziel zwracającymi nowy ułamek.
 * Dla chętnych: przeciąż operatory + - * / (public static Ulamek operator +(Ulamek a, Ulamek b))
 * i oblicz sumę 1/1 + 1/2 + … + 1/10 jako ułamek.
 */

using System;
using System.Text;

namespace Lab04
{
    /*
     * Uzasadnienie wyboru struktury (readonly struct):
     * Ułamek reprezentuje niewielką, niezmienną wartość matematyczną (16 bajtów: dwa pola long).
     * Zastosowanie struktury zapewnia semantykę wartościową (kopiowanie wartości przy przypisaniu
     * i porównywanie stanów), bez alokacji na stercie – analogicznie do typów liczbowych w .NET.
     */
    readonly struct Ulamek
    {
        public long Licznik { get; }
        public long Mianownik { get; }

        public Ulamek(long licznik, long mianownik = 1)
        {
            if (mianownik == 0)
            {
                throw new ArgumentException("Mianownik ułamka nie może być równy zero.", nameof(mianownik));
            }

            // Normalizacja znaku: minus zawsze przy liczniku
            if (mianownik < 0)
            {
                licznik = -licznik;
                mianownik = -mianownik;
            }

            if (licznik == 0)
            {
                Licznik = 0;
                Mianownik = 1;
            }
            else
            {
                long dzielnik = Nwd(Math.Abs(licznik), mianownik);
                Licznik = licznik / dzielnik;
                Mianownik = mianownik / dzielnik;
            }
        }

        public Ulamek Dodaj(Ulamek inny) =>
            new Ulamek(Licznik * inny.Mianownik + inny.Licznik * Mianownik, Mianownik * inny.Mianownik);

        public Ulamek Odejmij(Ulamek inny) =>
            new Ulamek(Licznik * inny.Mianownik - inny.Licznik * Mianownik, Mianownik * inny.Mianownik);

        public Ulamek Pomnoz(Ulamek inny) =>
            new Ulamek(Licznik * inny.Licznik, Mianownik * inny.Mianownik);

        public Ulamek Podziel(Ulamek inny)
        {
            if (inny.Licznik == 0)
            {
                throw new DivideByZeroException("Nie można dzielić przez ułamek o wartości 0.");
            }
            return new Ulamek(Licznik * inny.Mianownik, Mianownik * inny.Licznik);
        }

        public static Ulamek operator +(Ulamek a, Ulamek b) => a.Dodaj(b);
        public static Ulamek operator -(Ulamek a, Ulamek b) => a.Odejmij(b);
        public static Ulamek operator *(Ulamek a, Ulamek b) => a.Pomnoz(b);
        public static Ulamek operator /(Ulamek a, Ulamek b) => a.Podziel(b);

        public double JakoDouble() => (double)Licznik / Mianownik;

        public override string ToString() => Mianownik == 1 ? $"{Licznik}" : $"{Licznik}/{Mianownik}";

        private static long Nwd(long a, long b)
        {
            while (b != 0)
            {
                long reszta = a % b;
                a = b;
                b = reszta;
            }
            return a;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Ulamek u1 = new Ulamek(6, 8);    // skraca się do 3/4
            Ulamek u2 = new Ulamek(-2, -6);  // skraca się do 1/3

            Console.WriteLine($"u1 = 6/8 po skróceniu:   {u1}");
            Console.WriteLine($"u2 = -2/-6 po skróceniu: {u2}");
            Console.WriteLine($"u1.Dodaj(u2)  = {u1.Dodaj(u2)}   | u1 + u2 = {u1 + u2}");
            Console.WriteLine($"u1.Odejmij(u2)= {u1.Odejmij(u2)}   | u1 - u2 = {u1 - u2}");
            Console.WriteLine($"u1.Pomnoz(u2) = {u1.Pomnoz(u2)}    | u1 * u2 = {u1 * u2}");
            Console.WriteLine($"u1.Podziel(u2)= {u1.Podziel(u2)}    | u1 / u2 = {u1 / u2}");

            // Próba utworzenia ułamka z mianownikiem 0
            try
            {
                _ = new Ulamek(5, 0);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"\nWalidacja mianownika = 0: {ex.Message}");
            }

            // Obliczenie sumy szeregu harmonicznego 1/1 + 1/2 + ... + 1/10 jako ułamek
            Ulamek suma = new Ulamek(0, 1);
            for (int k = 1; k <= 10; k++)
            {
                suma += new Ulamek(1, k);
            }

            Console.WriteLine();
            Console.WriteLine($"Suma 1/1 + 1/2 + ... + 1/10 = {suma} (dziesiętnie: {suma.JakoDouble():F6})");
        }
    }
}
