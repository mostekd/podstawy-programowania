namespace NMS_Monitor;

// Klasa obslugujaca interfejs tekstowy uzytkownika, tabele oraz Live Dashboard (wymaganie W2)
public class MenuGlowne
{
    public const int OdswiezanieDashboarduMs = 3000;
    public const int DomyslnaSeriaPakietow = 4;

    private readonly BazaUrzadzen _baza;
    private readonly MonitorSieci _monitor;

    public MenuGlowne(BazaUrzadzen baza, MonitorSieci monitor)
    {
        _baza = baza;
        _monitor = monitor;
    }

    public void Uruchom()
    {
        bool czyDziala = true;
        while (czyDziala)
        {
            PomocnikKonsoli.WyczyscEkran();
            PokazMenu();
            Console.Write("Wybierz opcje (0-9): ");
            string wybor = (Console.ReadLine() ?? "").Trim();
            Console.WriteLine();
            WykonajOpcje(wybor, ref czyDziala);
        }
    }

    private void PokazMenu()
    {
        PomocnikKonsoli.WypiszKolorowo("======================================================================", ConsoleColor.Cyan);
        PomocnikKonsoli.WypiszKolorowo("   NMS_Monitor (.NET 11) - Ewidencja i Monitoring Sieci oraz CCTV     ", ConsoleColor.Cyan);
        PomocnikKonsoli.WypiszKolorowo("======================================================================", ConsoleColor.Cyan);
        Console.WriteLine($" Liczba urzadzen w bazie: {_baza.LiczbaUrzadzen}");
        Console.WriteLine("----------------------------------------------------------------------");
        Console.WriteLine(" 1. Wyswietl tabele urzadzen (oraz sortowanie wg kosztu)");
        Console.WriteLine(" 2. Dodaj nowe urzadzenie");
        Console.WriteLine(" 3. Edytuj istniejace urzadzenie");
        Console.WriteLine(" 4. Usun urzadzenie");
        Console.WriteLine(" 5. Wyszukaj urzadzenia (po nazwie, IP lub kategorii)");
        Console.WriteLine(" 6. Pinguj wybrane urzadzenie (jednorazowo lub seryjnie)");
        Console.WriteLine(" 7. Pinguj wszystkie urzadzenia (test calej sieci)");
        Console.WriteLine(" 8. Live Dashboard - ciagly monitoring na zywo");
        Console.WriteLine(" 9. Raport kosztow sprzetu i historia awarii (stos incydentow)");
        Console.WriteLine(" 0. Zapisz dane i zakoncz program");
        Console.WriteLine("----------------------------------------------------------------------");
    }

    private void WykonajOpcje(string wybor, ref bool czyDziala)
    {
        switch (wybor)
        {
            case "1": PokazBazeUrzadzen(); break;
            case "2": DodajNoweUrzadzenie(); break;
            case "3": EdytujIstniejaceUrzadzenie(); break;
            case "4": UsunWybraneUrzadzenie(); break;
            case "5": WyszukajWBazie(); break;
            case "6": PingujPojedynczeLubSeryjne(); break;
            case "7": PingujCalaSiec(); break;
            case "8": UruchomLiveDashboard(); break;
            case "9": PokazRaportIAwarie(); break;
            case "0":
                _baza.ZapiszDoPliku();
                PomocnikKonsoli.WypiszKolorowo("Dane zapisane do pliku devices.txt. Do widzenia!", ConsoleColor.Green);
                czyDziala = false;
                break;
            default:
                PomocnikKonsoli.WypiszKolorowo("Nieznana opcja. Wybierz numer od 0 do 9.", ConsoleColor.Yellow);
                PomocnikKonsoli.CzekajNaEnter();
                break;
        }
    }

    private void PokazBazeUrzadzen()
    {
        List<Urzadzenie> lista = _baza.PobierzWszystkie();
        RysujTabele(lista);

        if (lista.Count > 1)
        {
            Console.Write("\nSortowanie wg kosztu: [R]osnaco, [M]alejaco, [Enter] pomin: ");
            string opcja = (Console.ReadLine() ?? "").Trim().ToUpper();
            if (opcja == "R" || opcja == "M")
            {
                List<Urzadzenie> posortowane = _baza.SortujWgKosztu(opcja == "R");
                Console.WriteLine();
                RysujTabele(posortowane);
            }
        }
        PomocnikKonsoli.CzekajNaEnter();
    }

    public void RysujTabele(List<Urzadzenie> lista)
    {
        if (lista.Count == 0)
        {
            PomocnikKonsoli.WypiszKolorowo("Brak urzadzen do wyswietlenia.", ConsoleColor.Yellow);
            return;
        }

        string linia = "+----+----------------------+-----------------+---------+--------+------------+--------+-------------+";
        Console.WriteLine(linia);
        Console.WriteLine("| ID | Nazwa urzadzenia     | Adres IPv4      | Kateg.  | SLA ms | Koszt PLN  | Ping   | Status      |");
        Console.WriteLine(linia);

        foreach (Urzadzenie u in lista)
        {
            string nazwa = PomocnikKonsoli.SkrocTekst(u.Nazwa, 20);
            string pingTekst = u.OstatniPingMs >= 0 ? $"{u.OstatniPingMs} ms" : "---";
            Console.Write($"| {u.Id,-2} | {nazwa,-20} | {u.AdresIp,-15} | {u.Kategoria,-7} | {u.ProgSlaMs,6} | {u.KosztZakupu,10:F2} | {pingTekst,6} | ");
            WypiszStatusKolorowo(u);
            Console.WriteLine(" |");
        }
        Console.WriteLine(linia);
    }

    private void WypiszStatusKolorowo(Urzadzenie u)
    {
        ConsoleColor kolor = u.OstatniStatus switch
        {
            StatusUrzadzenia.Online => ConsoleColor.Green,
            StatusUrzadzenia.WysokiPing => ConsoleColor.Yellow,
            StatusUrzadzenia.Offline => ConsoleColor.Red,
            _ => ConsoleColor.DarkGray
        };
        string tekst = $"{u.PobierzTekstStatusu(),-11}";
        PomocnikKonsoli.WypiszKolorowo(tekst, kolor, false);
    }

    private void DodajNoweUrzadzenie()
    {
        PomocnikKonsoli.WypiszKolorowo("--- DODAWANIE NOWEGO URZADZENIA ---", ConsoleColor.Cyan);
        int noweId = _baza.WygenerujNoweId();
        string nazwa = PomocnikKonsoli.WczytajTekst("Podaj nazwe urzadzenia: ");
        string ip = PomocnikKonsoli.WczytajAdresIp("Podaj adres IPv4 (np. 192.168.1.10): ");
        KategoriaUrzadzenia kat = PomocnikKonsoli.WczytajKategorie();
        int sla = PomocnikKonsoli.WczytajLiczbeCalkowita("Dopuszczalny prog pingu SLA (1-5000 ms): ", Urzadzenie.MinProgSlaMs, Urzadzenie.MaxProgSlaMs);
        decimal koszt = PomocnikKonsoli.WczytajKwote("Koszt zakupu sprzetu (PLN): ", 0m, Urzadzenie.MaxKosztZakupu);

        Urzadzenie nowe = new Urzadzenie(noweId, nazwa, ip, kat, sla, koszt);
        _baza.Dodaj(nowe);
        PomocnikKonsoli.WypiszKolorowo($"Dodano i zapisano: {nowe.PobierzOpis()}", ConsoleColor.Green);
        PomocnikKonsoli.CzekajNaEnter();
    }

    private void EdytujIstniejaceUrzadzenie()
    {
        RysujTabele(_baza.PobierzWszystkie());
        if (_baza.LiczbaUrzadzen == 0) { PomocnikKonsoli.CzekajNaEnter(); return; }

        int id = PomocnikKonsoli.WczytajLiczbeCalkowita("\nPodaj ID urzadzenia do edycji: ", 1, 99999);
        if (!_baza.TryZnajdzPoId(id, out Urzadzenie edytowane))
        {
            PomocnikKonsoli.WypiszKolorowo("Nie znaleziono urzadzenia o podanym ID.", ConsoleColor.Red);
            PomocnikKonsoli.CzekajNaEnter();
            return;
        }

        Console.WriteLine($"Edytujesz: {edytowane.PobierzOpis()}");
        edytowane.Nazwa = PomocnikKonsoli.WczytajTekst("Nowa nazwa: ");
        edytowane.AdresIp = PomocnikKonsoli.WczytajAdresIp("Nowy adres IPv4: ");
        edytowane.Kategoria = PomocnikKonsoli.WczytajKategorie();
        edytowane.ProgSlaMs = PomocnikKonsoli.WczytajLiczbeCalkowita("Nowy prog SLA (1-5000 ms): ", Urzadzenie.MinProgSlaMs, Urzadzenie.MaxProgSlaMs);
        edytowane.KosztZakupu = PomocnikKonsoli.WczytajKwote("Nowy koszt zakupu (PLN): ", 0m, Urzadzenie.MaxKosztZakupu);

        _baza.ZapiszDoPliku();
        PomocnikKonsoli.WypiszKolorowo("Zmiany zostaly zapisane w pliku devices.txt.", ConsoleColor.Green);
        PomocnikKonsoli.CzekajNaEnter();
    }

    private void UsunWybraneUrzadzenie()
    {
        RysujTabele(_baza.PobierzWszystkie());
        if (_baza.LiczbaUrzadzen == 0) { PomocnikKonsoli.CzekajNaEnter(); return; }

        int id = PomocnikKonsoli.WczytajLiczbeCalkowita("\nPodaj ID urzadzenia do usuniecia: ", 1, 99999);
        if (!_baza.TryZnajdzPoId(id, out Urzadzenie wybrane))
        {
            PomocnikKonsoli.WypiszKolorowo("Nie znaleziono urzadzenia o podanym ID.", ConsoleColor.Red);
            PomocnikKonsoli.CzekajNaEnter();
            return;
        }

        Console.Write($"Czy na pewno usunac '{wybrane.Nazwa}'? (T/N): ");
        string potwierdzenie = (Console.ReadLine() ?? "").Trim().ToUpper();
        if (potwierdzenie == "T")
        {
            _baza.UsunPoId(id);
            PomocnikKonsoli.WypiszKolorowo("Urzadzenie zostalo usuniete.", ConsoleColor.Green);
        }
        else
        {
            Console.WriteLine("Anulowano usuwanie.");
        }
        PomocnikKonsoli.CzekajNaEnter();
    }

    private void WyszukajWBazie()
    {
        string fraza = PomocnikKonsoli.WczytajTekst("Podaj fraze do wyszukania (nazwa, IP lub kategoria): ");
        List<Urzadzenie> wyniki = _baza.Wyszukaj(fraza);
        Console.WriteLine($"\nZnaleziono pasujacych urzadzen: {wyniki.Count}");
        RysujTabele(wyniki);

        // Przyklad uzycia polimorfizmu poprzez referencje klasy bazowej ElementSieci
        foreach (ElementSieci element in wyniki)
        {
            Console.WriteLine(" -> " + element.PobierzOpis());
        }
        PomocnikKonsoli.CzekajNaEnter();
    }

    private void PingujPojedynczeLubSeryjne()
    {
        RysujTabele(_baza.PobierzWszystkie());
        if (_baza.LiczbaUrzadzen == 0) { PomocnikKonsoli.CzekajNaEnter(); return; }

        int id = PomocnikKonsoli.WczytajLiczbeCalkowita("\nPodaj ID urzadzenia do badania Ping: ", 1, 99999);
        if (!_baza.TryZnajdzPoId(id, out Urzadzenie urz))
        {
            PomocnikKonsoli.WypiszKolorowo("Nie znaleziono urzadzenia o podanym ID.", ConsoleColor.Red);
            PomocnikKonsoli.CzekajNaEnter();
            return;
        }

        int tryb = PomocnikKonsoli.WczytajLiczbeCalkowita("Tryb badania: 1 - Pojedynczy Ping | 2 - Seria pakietow: ", 1, 2);
        if (tryb == 1)
        {
            _monitor.PingujUrzadzenie(urz);
            Console.Write("Wynik badania: ");
            WypiszStatusKolorowo(urz);
            Console.WriteLine(urz.OstatniPingMs >= 0 ? $" (czas: {urz.OstatniPingMs} ms, SLA: {urz.ProgSlaMs} ms)" : " (brak odpowiedzi)");
        }
        else
        {
            int ile = PomocnikKonsoli.WczytajLiczbeCalkowita("Liczba pakietow w serii (2-10): ", 2, 10);
            int odebrane = _monitor.PingujUrzadzenie(urz, ile, out int sredni);
            Console.WriteLine($"Podsumowanie serii: odebrano {odebrane}/{ile}, sredni ping: {(sredni >= 0 ? sredni + " ms" : "---")}");
        }
        PomocnikKonsoli.CzekajNaEnter();
    }

    private void PingujCalaSiec()
    {
        List<Urzadzenie> lista = _baza.PobierzWszystkie();
        if (lista.Count == 0)
        {
            PomocnikKonsoli.WypiszKolorowo("Baza urzadzen jest pusta.", ConsoleColor.Yellow);
            PomocnikKonsoli.CzekajNaEnter();
            return;
        }

        Console.WriteLine("Trwa wysylanie pakietow ICMP Ping do wszystkich urzadzen...");
        int online = 0, wysokiPing = 0, offline = 0;

        foreach (Urzadzenie u in lista)
        {
            Console.Write($" Sprawdzanie {u.Nazwa} ({u.AdresIp})... ");
            StatusUrzadzenia stan = _monitor.PingujUrzadzenie(u);
            WypiszStatusKolorowo(u);
            Console.WriteLine();

            if (stan == StatusUrzadzenia.Online) online++;
            else if (stan == StatusUrzadzenia.WysokiPing) wysokiPing++;
            else offline++;
        }

        Console.WriteLine();
        RysujTabele(lista);
        Console.WriteLine($"Podsumowanie: ONLINE={online}, WYS. PING={wysokiPing}, OFFLINE={offline}");
        PomocnikKonsoli.CzekajNaEnter();
    }

    private void UruchomLiveDashboard()
    {
        List<Urzadzenie> lista = _baza.PobierzWszystkie();
        if (lista.Count == 0)
        {
            PomocnikKonsoli.WypiszKolorowo("Brak urzadzen do monitorowania.", ConsoleColor.Yellow);
            PomocnikKonsoli.CzekajNaEnter();
            return;
        }

        bool aktywny = true;
        int cykl = 1;
        while (aktywny)
        {
            foreach (Urzadzenie u in lista) _monitor.PingujUrzadzenie(u);

            PomocnikKonsoli.WyczyscEkran();
            PomocnikKonsoli.WypiszKolorowo($"=== LIVE DASHBOARD (Cykl #{cykl} | {DateTime.Now:HH:mm:ss}) - Nacisnij [Q], aby zakonczyc ===", ConsoleColor.Cyan);
            RysujTabele(lista);

            Console.WriteLine("\nOstatnie incydenty i alerty (ze stosu):");
            List<Incydent> ostatnie = _baza.PobierzOstatnieIncydenty(5);
            if (ostatnie.Count == 0) Console.WriteLine(" Brak zarejestrowanych awarii w biezacej sesji.");
            foreach (Incydent inc in ostatnie)
                PomocnikKonsoli.WypiszKolorowo(" " + inc.FormatujWpisLogu(), ConsoleColor.Yellow);

            aktywny = !CzyNacisnietoWyjscie(OdswiezanieDashboarduMs);
            cykl++;
        }
    }

    private bool CzyNacisnietoWyjscie(int czasOczekiwaniaMs)
    {
        if (Console.IsInputRedirected) return true;

        int uplynelo = 0;
        while (uplynelo < czasOczekiwaniaMs)
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo klawisz = Console.ReadKey(true);
                if (klawisz.Key == ConsoleKey.Q || klawisz.Key == ConsoleKey.Escape)
                    return true;
            }
            Thread.Sleep(100);
            uplynelo += 100;
        }
        return false;
    }

    private void PokazRaportIAwarie()
    {
        PomocnikKonsoli.WypiszKolorowo("--- STATYSTYKI KOSZTOW INFRASTRUKTURY ---", ConsoleColor.Cyan);
        var stat = _baza.ObliczStatystykiKosztow();
        Console.WriteLine($" Laczna wartosc sprzetu : {stat.Suma:F2} PLN");
        Console.WriteLine($" Sredni koszt urzadzenia: {stat.Srednia:F2} PLN");
        Console.WriteLine($" Najtansze urzadzenie   : {stat.Min:F2} PLN");
        Console.WriteLine($" Najdrozsze urzadzenie  : {stat.Max:F2} PLN");

        Console.WriteLine("\n Koszty w podziale na kategorie (Dictionary):");
        Dictionary<KategoriaUrzadzenia, decimal> wgKat = _baza.ObliczKosztyWgKategorii();
        foreach (KeyValuePair<KategoriaUrzadzenia, decimal> para in wgKat)
        {
            Console.WriteLine($"  - {para.Key,-8}: {para.Value,10:F2} PLN");
        }

        PomocnikKonsoli.WypiszKolorowo("\n--- NAJNOWSZE INCYDENTY NA STOSIE (LIFO) ---", ConsoleColor.Cyan);
        List<Incydent> incydenty = _baza.PobierzOstatnieIncydenty(10);
        if (incydenty.Count == 0)
            Console.WriteLine(" Brak zarejestrowanych incydentow w tej sesji (sprawdz opcje Ping lub plik awarie.log).");
        else
            foreach (Incydent inc in incydenty)
                PomocnikKonsoli.WypiszKolorowo(" " + inc.FormatujWpisLogu(), ConsoleColor.Yellow);

        PomocnikKonsoli.CzekajNaEnter();
    }
}
