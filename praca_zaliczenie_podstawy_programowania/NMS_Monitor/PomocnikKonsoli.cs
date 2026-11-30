using System.Globalization;

namespace NMS_Monitor;

// Wielokrotnego uzytku metody walidacji wejscia oraz formatowania konsoli (wymagania W8, W9)
public static class PomocnikKonsoli
{
    public static string WczytajTekst(string komunikat)
    {
        string tekst;
        bool poprawne = false;
        do
        {
            Console.Write(komunikat);
            tekst = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(tekst))
                WypiszKolorowo("Blad: pole nie moze byc puste.", ConsoleColor.Red);
            else if (tekst.Contains(BazaUrzadzen.SeparatorCsv))
                WypiszKolorowo($"Blad: tekst nie moze zawierac znaku '{BazaUrzadzen.SeparatorCsv}'.", ConsoleColor.Red);
            else
                poprawne = true;
        } while (!poprawne);

        return tekst.Trim();
    }

    public static int WczytajLiczbeCalkowita(string komunikat, int min, int max)
    {
        int wartosc;
        bool poprawne = false;
        do
        {
            Console.Write(komunikat);
            string wejscie = Console.ReadLine() ?? "";
            if (int.TryParse(wejscie.Trim(), out wartosc) && wartosc >= min && wartosc <= max)
                poprawne = true;
            else
                WypiszKolorowo($"Blad: podaj liczbe calkowita z zakresu {min} - {max}.", ConsoleColor.Red);
        } while (!poprawne);

        return wartosc;
    }

    public static decimal WczytajKwote(string komunikat, decimal min, decimal max)
    {
        decimal kwota;
        bool poprawne = false;
        do
        {
            Console.Write(komunikat);
            string wejscie = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
            if (decimal.TryParse(wejscie, NumberStyles.Number, CultureInfo.InvariantCulture, out kwota)
                && kwota >= min && kwota <= max)
            {
                poprawne = true;
            }
            else
            {
                WypiszKolorowo($"Blad: podaj poprawna kwote z zakresu {min:F2} - {max:F2} PLN.", ConsoleColor.Red);
            }
        } while (!poprawne);

        return Math.Round(kwota, 2);
    }

    public static string WczytajAdresIp(string komunikat)
    {
        string ip;
        bool poprawne;
        do
        {
            Console.Write(komunikat);
            ip = (Console.ReadLine() ?? "").Trim();
            poprawne = WalidujAdresIp(ip, out string blad);
            if (!poprawne)
                WypiszKolorowo($"Blad: {blad}", ConsoleColor.Red);
        } while (!poprawne);

        return ip;
    }

    // Parsowanie i walidacja adresu IPv4 przy uzyciu Split, char.IsDigit i TryParse (wymaganie W8)
    public static bool WalidujAdresIp(string ip, out string komunikatBledu)
    {
        komunikatBledu = "";
        if (string.IsNullOrWhiteSpace(ip))
        {
            komunikatBledu = "Adres IP nie moze byc pusty.";
            return false;
        }

        string[] oktety = ip.Split('.');
        if (oktety.Length != 4)
        {
            komunikatBledu = "Adres IPv4 musi skladac sie z 4 czesci oddzielonych kropkami (np. 192.168.1.1).";
            return false;
        }

        foreach (string oktet in oktety)
        {
            if (oktet.Length == 0 || oktet.Length > 3)
            {
                komunikatBledu = "Kazdy oktet adresu IP musi miec od 1 do 3 cyfr.";
                return false;
            }
            foreach (char znak in oktet)
            {
                if (!char.IsDigit(znak))
                {
                    komunikatBledu = "Adres IPv4 moze zawierac wylacznie cyfry i kropki.";
                    return false;
                }
            }
            if (!int.TryParse(oktet, out int liczba) || liczba < 0 || liczba > 255)
            {
                komunikatBledu = "Kazdy oktet adresu IP musi miescic sie w przedziale 0 - 255.";
                return false;
            }
        }
        return true;
    }

    public static KategoriaUrzadzenia WczytajKategorie()
    {
        Console.WriteLine("Wybierz kategorie: 1 - Siec | 2 - Serwer | 3 - CCTV");
        int wybor = WczytajLiczbeCalkowita("Twoj wybor (1-3): ", 1, 3);
        return (KategoriaUrzadzenia)wybor;
    }

    public static void WypiszKolorowo(string tekst, ConsoleColor kolor, bool nowaLinia = true)
    {
        Console.ForegroundColor = kolor;
        if (nowaLinia) Console.WriteLine(tekst);
        else Console.Write(tekst);
        Console.ResetColor();
    }

    public static string SkrocTekst(string tekst, int maxDlugosc)
    {
        if (string.IsNullOrEmpty(tekst) || tekst.Length <= maxDlugosc) return tekst;
        return tekst.Substring(0, maxDlugosc - 3) + "...";
    }

    public static void WyczyscEkran()
    {
        try { if (!Console.IsOutputRedirected) Console.Clear(); }
        catch { }
    }

    public static void CzekajNaEnter()
    {
        Console.WriteLine();
        Console.Write("Nacisnij [Enter], aby wrocic do menu...");
        Console.ReadLine();
    }
}
