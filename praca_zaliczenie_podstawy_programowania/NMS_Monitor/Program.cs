using System.Text;

namespace NMS_Monitor;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        Console.Title = "NMS_Monitor - System Monitorowania Sieci i CCTV (.NET 11)";

        string sciezkaBazy = UstaliSciezkePliku(BazaUrzadzen.DomyslnyPlikUrzadzen);
        string katalog = Path.GetDirectoryName(Path.GetFullPath(sciezkaBazy)) ?? ".";
        string sciezkaLogow = Path.Combine(katalog, BazaUrzadzen.DomyslnyPlikLogow);

        BazaUrzadzen baza = new BazaUrzadzen(sciezkaBazy, sciezkaLogow);
        baza.WczytajZPliku();

        MonitorSieci monitor = new MonitorSieci(baza);
        MenuGlowne menu = new MenuGlowne(baza, monitor);
        menu.Uruchom();
    }

    // Pomocnicze wyszukanie pliku danych niezaleznie od tego, czy uruchomiono z VS (F5) czy z konsoli
    static string UstaliSciezkePliku(string nazwaPliku)
    {
        if (File.Exists(nazwaPliku)) return nazwaPliku;

        string wProjekcie = Path.Combine("NMS_Monitor", nazwaPliku);
        if (File.Exists(wProjekcie)) return wProjekcie;

        string wyzejZBin = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", nazwaPliku);
        if (File.Exists(wyzejZBin)) return Path.GetFullPath(wyzejZBin);

        return nazwaPliku;
    }
}
