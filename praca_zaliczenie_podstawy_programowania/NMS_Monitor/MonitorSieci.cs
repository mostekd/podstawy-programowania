using System.Net.NetworkInformation;

namespace NMS_Monitor;

// Klasa odpowiedzialna za aktywne badanie dostepnosci urzadzen przez ICMP Ping
public class MonitorSieci
{
    public const int DomyslnyTimeoutMs = 900;

    private readonly BazaUrzadzen _baza;

    public MonitorSieci(BazaUrzadzen baza)
    {
        _baza = baza;
    }

    // Przeciazenie 1: pojedynczy pakiet Ping z parametrem opcjonalnym timeoutMs (wymaganie W7)
    public StatusUrzadzenia PingujUrzadzenie(Urzadzenie urz, int timeoutMs = DomyslnyTimeoutMs)
    {
        StatusUrzadzenia poprzedniStatus = urz.OstatniStatus;

        try
        {
            using (Ping ping = new Ping())
            {
                PingReply odpowiedz = ping.Send(urz.AdresIp, timeoutMs);
                if (odpowiedz.Status == IPStatus.Success)
                {
                    urz.OstatniPingMs = (int)odpowiedz.RoundtripTime;
                    urz.OstatniStatus = urz.OstatniPingMs > urz.ProgSlaMs
                        ? StatusUrzadzenia.WysokiPing
                        : StatusUrzadzenia.Online;
                }
                else
                {
                    UstawStanAwarii(urz);
                }
            }
        }
        catch (Exception)
        {
            UstawStanAwarii(urz);
        }

        SprawdzIZapiszZmianeStanu(urz, poprzedniStatus);
        return urz.OstatniStatus;
    }

    // Przeciazenie 2: seryjny Ping (np. 4 pakiety) z obliczeniem sredniego czasu (wymagania W4, W7)
    public int PingujUrzadzenie(Urzadzenie urz, int liczbaPakietow, out int sredniPingMs)
    {
        int odebrane = 0;
        int sumaCzasow = 0;

        for (int nr = 1; nr <= liczbaPakietow; nr++)
        {
            StatusUrzadzenia stan = PingujUrzadzenie(urz, DomyslnyTimeoutMs);
            if (stan != StatusUrzadzenia.Offline)
            {
                odebrane++;
                sumaCzasow += urz.OstatniPingMs;
                Console.WriteLine($"  Pakiet #{nr}: odpowiedz z {urz.AdresIp} czas={urz.OstatniPingMs} ms ({urz.PobierzTekstStatusu()})");
            }
            else
            {
                PomocnikKonsoli.WypiszKolorowo($"  Pakiet #{nr}: uplynal limit czasu zadania ({urz.AdresIp})", ConsoleColor.Red);
            }
            if (nr < liczbaPakietow) Thread.Sleep(250);
        }

        sredniPingMs = odebrane > 0 ? sumaCzasow / odebrane : -1;
        return odebrane;
    }

    private void UstawStanAwarii(Urzadzenie urz)
    {
        urz.OstatniPingMs = -1;
        urz.OstatniStatus = StatusUrzadzenia.Offline;
    }

    // Rejestruje zdarzenie w awarie.log i na stosie, gdy urzadzenie ulegnie awarii lub wroci do pracy
    private void SprawdzIZapiszZmianeStanu(Urzadzenie urz, StatusUrzadzenia poprzedniStatus)
    {
        if (urz.OstatniStatus == StatusUrzadzenia.Offline && poprzedniStatus != StatusUrzadzenia.Offline)
        {
            Incydent awaria = new Incydent(
                DateTime.Now,
                urz.Nazwa,
                urz.AdresIp,
                "AWARIA (OFFLINE)",
                "Urzadzenie przestalo odpowiadac na pakiety ICMP Ping");
            _baza.ZarejestrujIncydent(awaria);
        }
        else if (poprzedniStatus == StatusUrzadzenia.Offline && urz.OstatniStatus != StatusUrzadzenia.Offline)
        {
            Incydent powrot = new Incydent(
                DateTime.Now,
                urz.Nazwa,
                urz.AdresIp,
                "POWROT DO PRACY",
                $"Urzadzenie wznowilo prace (czas odpowiedzi: {urz.OstatniPingMs} ms)");
            _baza.ZarejestrujIncydent(powrot);
        }
    }
}
