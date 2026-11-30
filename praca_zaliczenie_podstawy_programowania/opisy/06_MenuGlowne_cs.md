# Opis linijka po linijce: `MenuGlowne.cs` (linie 1–353)

Powiązany plik źródłowy: [MenuGlowne.cs](file:///c:/Users/Dawid/Desktop/praca_zaliczenie_podstawy_programowania/NMS_Monitor/MenuGlowne.cs)

Klasa `MenuGlowne` spina cały program od strony użytkownika (wymaganie **W2**): wyświetla główne menu tekstowe, obsługuje opcje `1`–`9` oraz `0`, rysuje wyrównane tabele z kolorami statusów i prowadzi ciągły monitoring w trybie **Live Dashboard**.

---

## Sekcja 1: Stałe, pola, konstruktor i pętla główna menu (linie 1–76)

### Linia 1
```csharp
namespace NMS_Monitor;
```
- **Co robi:** Włącza klasę `MenuGlowne` do przestrzeni nazw `NMS_Monitor`.

### Linia 2
*(Pusta linia)* – odstęp wizualny.

### Linia 3
```csharp
// Klasa obslugujaca interfejs tekstowy uzytkownika, tabele oraz Live Dashboard (wymaganie W2)
```
- **Co robi:** Komentarz opisujący przeznaczenie klasy.

### Linia 4
```csharp
public class MenuGlowne
```
- **Co robi:** Deklaruje publiczną klasę `MenuGlowne`.
- **Odwołania:** Tworzona i uruchamiana w `Program.cs` (linie 21–22).

### Linia 5
```csharp
{
```
- **Co robi:** Otwiera ciało klasy `MenuGlowne` (zamykane w linii 353).

### Linie 6–7
```csharp
    public const int OdswiezanieDashboarduMs = 3000;
    public const int DomyslnaSeriaPakietow = 4;
```
- **Co robi:** Definiuje stałe konfiguracyjne interfejsu:
  - Linia 6 (`3000`): odstęp 3000 milisekund (3 sekundy) między kolejnymi cyklami odświeżania w Live Dashboardzie (używana w linii 303).
  - Linia 7 (`4`): stała pomocnicza dla standardowej serii 4 pakietów ICMP.

### Linia 8
*(Pusta linia)* – odstęp wizualny.

### Linie 9–10
```csharp
    private readonly BazaUrzadzen _baza;
    private readonly MonitorSieci _monitor;
```
- **Co robi:** Prywatne pola przechowujące referencje do obiektu bazy urządzeń (`_baza`) oraz modułu pingującego (`_monitor`).
- **Jak działa:** Klasa `MenuGlowne` nie przechowuje danych ani nie wysyła sama pakietów sieciowych – zleca te zadania obiektom `_baza` oraz `_monitor` (oddzielenie interfejsu użytkownika od logiki biznesowej, wymagane w kryterium **A2** PDF).

### Linia 11
*(Pusta linia)* – odstęp przed konstruktorem.

### Linie 12–16
```csharp
    public MenuGlowne(BazaUrzadzen baza, MonitorSieci monitor)
    {
        _baza = baza;
        _monitor = monitor;
    }
```
- **Co robi:** Konstruktor zapisujący przekazane z `Program.cs` obiekty `baza` i `monitor` w polach prywatnych.

### Linia 17
*(Pusta linia)* – odstęp wizualny.

### Linie 18–30
```csharp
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
```
- **Co robi:** Główna pętla działania programu (wymagania **W2** oraz **W4**).
- **Jak działa krok po kroku:**
  - Linia 20: ustawia flagę `czyDziala = true`.
  - Linia 21: pętla `while (czyDziala)` kręci się w kółko tak długo, jak `czyDziala` ma wartość `true`.
  - Linia 23: czyści ekran przed narysowaniem menu (`PomocnikKonsoli.WyczyscEkran()`).
  - Linia 24: drukuje listę opcji wywołując `PokazMenu()` z linii 32.
  - Linie 25–26: prosi użytkownika o wybór i wczytuje wpisany napis bez skrajnych spacji.
  - Linia 27: wypisuje pustą linię odstępu pod menu.
  - Linia 28: przekazuje wpisany `wybor` oraz zmienną `ref czyDziala` (przez referencję!) do metody `WykonajOpcje` z linii 52. Dzięki słowu `ref`, gdy `WykonajOpcje` ustawi `czyDziala = false` dla opcji `"0"`, pętla `while` w linii 21 zakończy się.

### Linia 31
*(Pusta linia)* – odstęp wizualny.

### Linie 32–50
```csharp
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
```
- **Co robi:** Wyświetla czytelny nagłówek w kolorze jasnoniebieskim (`ConsoleColor.Cyan`), aktualny licznik urządzeń pobrany z właściwości `_baza.LiczbaUrzadzen` (`BazaUrzadzen.cs`, linia 17) oraz pełną listę 9 funkcji merytorycznych i opcji wyjścia `0`.

### Linia 51
*(Pusta linia)* – odstęp wizualny.

### Linie 52–75
```csharp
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
```
- **Co robi:** Rozgałęzia działanie programu za pomocą klasycznej instrukcji `switch` (wymaganie **W4**) oraz modyfikuje flagę `ref bool czyDziala` (wymaganie **W7**):
  - Linie 56–64: dla wyborów `"1"` do `"9"` wywołują odpowiednie metody prywatne zdefiniowane niżej w tym pliku, a słowo `break;` wychodzi ze `switch`.
  - Linie 65–69 (`case "0"`): zapisuje bazę do pliku `_baza.ZapiszDoPliku()`, wyświetla pożegnanie na zielono i ustawia `czyDziala = false`, co zatrzymuje pętlę główną w `Uruchom()`.
  - Linie 70–73 (`default`): jeśli użytkownik wpisał cokolwiek innego (np. `"99"` lub `"abc"`), informuje na żółto o nieznanej opcji i czeka na `Enter`.

### Linia 76
*(Pusta linia)* – odstęp wizualny.

---

## Sekcja 2: Wyświetlanie tabeli, sortowanie i kolorowanie statusów (linie 77–132)

### Linie 77–94
```csharp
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
```
- **Co robi:** Realizuje opcję `1` – pokazuje wszystkie urządzenia w tabeli i umożliwia ich posortowanie wg kosztu zakupu.
- **Jak działa:**
  - Linie 79–80: pobiera kopię listy urządzeń z `_baza.PobierzWszystkie()` i przekazuje ją do `RysujTabele(lista)`.
  - Linia 82: jeśli w bazie są co najmniej 2 urządzenia (`Count > 1`), pyta o kierunek sortowania.
  - Linia 85: `.ToUpper()` zamienia małą literę `"r"` lub `"m"` na wielką `"R"` / `"M"`.
  - Linia 88: wywołuje własny algorytm bąbelkowy `_baza.SortujWgKosztu(opcja == "R")` (`BazaUrzadzen.cs`, linia 107) – wyrażenie logiczne `opcja == "R"` przekazuje `true` dla sortowania rosnącego i `false` dla malejącego!
  - Linia 90: rysuje posortowaną tabelę.

### Linia 95
*(Pusta linia)* – odstęp wizualny.

### Linie 96–118
```csharp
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
```
- **Co robi:** Drukuje idealnie wyrównaną tabelę ASCII dla dowolnej przekazanej listy urządzeń (wymaganie **W8** – formatowanie wyników w tabelach).
- **Jak działa linia po linii:**
  - Linie 98–102: jeśli przekazana lista jest pusta (np. brak wyników wyszukiwania), wypisuje żółty komunikat i kończy metodę (`return;`).
  - Linie 104–107: drukuje górną ramkę i nagłówki 8 kolumn tabeli.
  - Linia 109: pętla `foreach` drukuje jeden wiersz tabeli dla każdego urządzenia `u`:
    - Linia 111: skraca nazwę maksymalnie do 20 znaków przez `PomocnikKonsoli.SkrocTekst(u.Nazwa, 20)`.
    - Linia 112: jeśli urządzenie było już pingowane i odpowiedziało (`OstatniPingMs >= 0`), tworzy napis np. `"15 ms"`, w przeciwnym razie `"---"`.
    - Linia 113: `Console.Write` wypisuje lewą część wiersza z wyrównaniem szerokości:
      - `,-2`, `,-20`, `,-15`, `,-7` (liczba ujemna po przecinku) = **wyrównaj do lewej** na tylu znakach,
      - `,6`, `,10:F2` (liczba dodatnia po przecinku) = **wyrównaj do prawej** (liczby wyglądają czytelnie, gdy jedności i grosze są pod sobą!).
    - Linia 114: wywołuje `WypiszStatusKolorowo(u)` (linia 120), która drukuje sam status w odpowiednim kolorze bez nowej linii.
    - Linia 115: domyka prawą krawędź wiersza `" |"` i przechodzi do nowej linii.
  - Linia 117: drukuje dolną krawędź tabeli.

### Linia 119
*(Pusta linia)* – odstęp wizualny.

### Linie 120–131
```csharp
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
```
- **Co robi:** Dobiera kolor czcionki do stanu urządzenia i wypisuje status wyrównany do 11 znaków.
- **Jak działa:**
  - Linie 122–128: wyrażenie `switch` przypisuje zielony dla `Online`, żółty dla `WysokiPing`, czerwony dla `Offline` oraz ciemnoszary (`DarkGray`) dla `Nieznany` (`BRAK DANYCH`).
  - Linia 129: pobiera napis z `u.PobierzTekstStatusu()` (`Modele.cs`, linia 118) i dopełnia go spacjami z prawej strony do dokładnie 11 znaków (`,-11`), aby prawa ramka tabeli była równa.
  - Linia 130: wypisuje kolorowy napis z trzecim argumentem `false` (bez łamania linii).

### Linia 132
*(Pusta linia)* – odstęp wizualny.

---

## Sekcja 3: Operacje CRUD – Dodawanie, Edycja, Usuwanie i Wyszukiwanie (linie 133–215)

### Linie 133–147
```csharp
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
```
- **Co robi:** Realizuje opcję `2` – prowadzi użytkownika krok po kroku przez formularz dodawania nowego urządzenia.
- **Jak działa:**
  - Linia 136: wyznacza wolny numer ID wywołując `_baza.WygenerujNoweId()`.
  - Linie 137–141: wczytuje kolejno każde pole za pomocą metod walidujących z `PomocnikKonsoli.cs`, przekazując stałe zakresów z klasy `Urzadzenie` (`MinProgSlaMs`, `MaxProgSlaMs`, `MaxKosztZakupu`).
  - Linie 143–144: tworzy obiekt `new Urzadzenie(...)` i zapisuje go wywołując `_baza.Dodaj(nowe)`.
  - Linia 145: potwierdza operację na zielono, wyświetlając opis z `nowe.PobierzOpis()`.

### Linia 148
*(Pusta linia)* – odstęp wizualny.

### Linie 149–172
```csharp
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
```
- **Co robi:** Realizuje opcję `3` – edycję danych istniejącego urządzenia.
- **Jak działa:**
  - Linie 151–152: najpierw wyświetla tabelę wszystkich urządzeń, aby użytkownik widział ich numery ID; jeśli baza jest pusta, kończy metodę.
  - Linie 154–160: pobiera numer ID i szuka obiektu przez `_baza.TryZnajdzPoId(id, out Urzadzenie edytowane)`. Jeśli zwróci `false`, wypisuje błąd i wychodzi.
  - Linie 162–167: pokazuje aktualne dane i wczytuje nowe wartości bezpośrednio do właściwości obiektu `edytowane`.
  - Linia 169: zapisuje zmienioną bazę na dysk przez `_baza.ZapiszDoPliku()`.

### Linia 173
*(Pusta linia)* – odstęp wizualny.

### Linie 174–199
```csharp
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
```
- **Co robi:** Realizuje opcję `4` – bezpieczne usuwanie urządzenia po ID z dodatkowym potwierdzeniem `T/N`.
- **Jak działa:** Linie 187–197 chronią przed przypadkowym skasowaniem sprzętu – tylko wyraźne wpisanie `"T"` (lub `"t"`) wywołuje `_baza.UsunPoId(id)` (`BazaUrzadzen.cs`, linia 76).

### Linia 200
*(Pusta linia)* – odstęp wizualny.

### Linie 201–214
```csharp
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
```
- **Co robi:** Realizuje opcję `5` – wyszukiwanie urządzeń po frazie oraz demonstrację polimorfizmu.
- **Jak działa:**
  - Linie 203–206: wczytuje frazę, filtruje bazę metodą `_baza.Wyszukaj(fraza)` (`BazaUrzadzen.cs`, linia 87) i rysuje tabelę znalezionych rekordów.
  - Linie 209–212: pętla `foreach (ElementSieci element in wyniki)` rzutuje w górę każdy obiekt `Urzadzenie` na referencję klasy bazowej `ElementSieci` i wywołuje `element.PobierzOpis()`. Dzięki mechanizmowi `virtual` / `override` uruchamia się pełna metoda z klasy `Urzadzenie` (`Modele.cs`, linia 112) – doskonały przykład polimorfizmu na obronę!

### Linia 215
*(Pusta linia)* – odstęp wizualny.

---

## Sekcja 4: Badanie Ping, Live Dashboard oraz Raport i Stos Awarii (linie 216–353)

### Linie 216–244
```csharp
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
```
- **Co robi:** Realizuje opcję `6` – badanie pojedynczego wybranego urządzenia jednym pakietem lub serią pakietów.
- **Jak działa:**
  - Linie 230–236 (`if (tryb == 1)`): wywołuje **pierwsze przeciążenie** `_monitor.PingujUrzadzenie(urz)` (`MonitorSieci.cs`, linia 18) i wypisuje kolorowy status wraz z czasem i progiem SLA.
  - Linie 237–242 (`else`): pyta o liczbę pakietów `2–10`, wywołuje **drugie przeciążenie** `_monitor.PingujUrzadzenie(urz, ile, out int sredni)` (`MonitorSieci.cs`, linia 50) i podsumowuje statystykę odebranych pakietów oraz średni czas RTT.

### Linia 245
*(Pusta linia)* – odstęp wizualny.

### Linie 246–275
```csharp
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
```
- **Co robi:** Realizuje opcję `7` – odpytuje po kolei całą sieć, pokazując postęp na żywo, a na końcu rysuje pełną zaktualizowaną tabelę i liczniki zbiorcze.
- **Jak działa:**
  - Linia 257: deklaruje w jednej linii 3 liczniki całkowite: `online`, `wysokiPing` oraz `offline`.
  - Linie 259–269: dla każdego urządzenia wysyła Ping, wypisuje kolorowy wynik i inkrementuje odpowiedni licznik w instrukcji `if / else if / else`.
  - Linie 272–273: rysuje tabelę z wypełnionymi kolumnami `Ping` oraz `Status` i wypisuje podsumowanie liczbowe.

### Linia 276
*(Pusta linia)* – odstęp wizualny.

### Linie 277–306
```csharp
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
```
- **Co robi:** Realizuje opcję `8` – ciągły monitoring na żywo (**Live Dashboard**, element rozszerzony **E3**).
- **Jak działa krok po kroku:**
  - Linie 287–289: uruchamia pętlę `while (aktywny)` z licznikiem cykli `cykl = 1`.
  - Linia 291: odpytuje pakietem Ping wszystkie urządzenia z listy.
  - Linie 293–295: czyści ekran, wypisuje pasek nagłówka z numerem cyklu i aktualną godziną `DateTime.Now:HH:mm:ss`, a następnie rysuje kolorową tabelę statusów.
  - Linie 297–301: pobiera do 5 najnowszych incydentów ze szczytu stosu (`_baza.PobierzOstatnieIncydenty(5)`) i wyświetla je pod tabelą na żółto.
  - Linie 303–304: wywołuje `CzyNacisnietoWyjscie(3000)` – jeśli użytkownik nie nacisnął `Q` ani `Esc`, metoda zwraca `false`, negacja `!` daje `aktywny = true`, licznik `cykl++` rośnie o 1 i rozpoczyna się kolejny obrót monitoringu!

### Linia 307
*(Pusta linia)* – odstęp wizualny.

### Linie 308–325
```csharp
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
```
- **Co robi:** Czeka zadany czas (3000 ms) między odświeżeniami Dashboardu, reagując **natychmiast** na naciśnięcie klawisza `Q` lub `Escape`.
- **Jak działa:**
  - Linia 310: jeśli wejście pochodzi z pliku testowego (`IsInputRedirected`), kończy po 1 cyklu.
  - Linie 312–323: zamiast zamrozić program na pełne 3 sekundy jednym `Thread.Sleep(3000)` (przez co klawisz `Q` reagowałby z opóźnieniem), dzieli czekanie na krótkie odcinki po `100 ms`.
  - Linia 315: `Console.KeyAvailable` sprawdza bez blokowania programu, czy w buforze klawiatury czeka wciśnięty klawisz.
  - Linie 317–319: `Console.ReadKey(true)` odczytuje klawisz bez wypisywania litery na ekranie (`true`), i jeśli był to `Q` lub `Escape`, natychmiast zwraca `true`.

### Linia 326
*(Pusta linia)* – odstęp wizualny.

### Linie 327–352
```csharp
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
```
- **Co robi:** Realizuje opcję `9` – kompleksowy raport finansowy oraz przegląd stosu ostatnich incydentów sieciowych.
- **Jak działa linia po linii:**
  - Linie 330–334: odbiera krotkę `stat` z `_baza.ObliczStatystykiKosztow()` (`BazaUrzadzen.cs`, linia 135) i wyświetla jej nazwane pola `stat.Suma`, `stat.Srednia`, `stat.Min` oraz `stat.Max`.
  - Linie 337–341: odbiera słownik `wgKat` z `_baza.ObliczKosztyWgKategorii()` (`BazaUrzadzen.cs`, linia 155) i w pętli `foreach` wypisuje każdą parę `KeyValuePair` (`para.Key` = nazwa kategorii, `para.Value` = suma PLN).
  - Linie 344–349: pobiera do 10 najnowszych zdarzeń ze stosu LIFO (`_baza.PobierzOstatnieIncydenty(10)`) i wypisuje każde sformatowane przez `inc.FormatujWpisLogu()`.

### Linia 353
```csharp
}
```
- **Co robi:** Zamyka klasę `MenuGlowne` i kończy plik `MenuGlowne.cs`.
