# Opis linijka po linijce: `MonitorSieci.cs` (linie 1–105)

Powiązany plik źródłowy: [MonitorSieci.cs](file:///c:/Users/Dawid/Desktop/praca_zaliczenie_podstawy_programowania/NMS_Monitor/MonitorSieci.cs)

Klasa `MonitorSieci` realizuje **aktywne badanie sieci protokołem ICMP Ping**: wysyła pojedyncze lub seryjne pakiety, mierzy czas odpowiedzi RTT, sprawdza próg SLA (`ONLINE` / `WYS. PING` / `OFFLINE`) i zgłasza awarie oraz powroty do pracy do obiektu `BazaUrzadzen`.

---

## Sekcja 1: Importy, stała, pole i konstruktor (linie 1–16)

### Linia 1
```csharp
using System.Net.NetworkInformation;
```
- **Co robi:** Importuje przestrzeń nazw sieciowych z biblioteki standardowej .NET.
- **Jak działa:** Udostępnia klasy `Ping` (narzędzie do wysyłania pakietów ICMP Echo Request), `PingReply` (odpowiedź z sieci) oraz typ wyliczeniowy `IPStatus` (np. `IPStatus.Success` lub `IPStatus.TimedOut`).
- **Odwołania:** Używana w liniach 24, 26 i 27.

### Linia 2
*(Pusta linia)* – odstęp wizualny.

### Linia 3
```csharp
namespace NMS_Monitor;
```
- **Co robi:** Przypisuje klasę `MonitorSieci` do przestrzeni nazw `NMS_Monitor`.

### Linia 4
*(Pusta linia)* – odstęp wizualny.

### Linia 5
```csharp
// Klasa odpowiedzialna za aktywne badanie dostepnosci urzadzen przez ICMP Ping
```
- **Co robi:** Komentarz opisujący zadanie klasy.

### Linia 6
```csharp
public class MonitorSieci
```
- **Co robi:** Deklaruje publiczną klasę `MonitorSieci`.
- **Odwołania:** Tworzona w `Program.cs` (linia 20) i przekazywana do `MenuGlowne`.

### Linia 7
```csharp
{
```
- **Co robi:** Otwiera ciało klasy `MonitorSieci` (zamykane w linii 105).

### Linia 8
```csharp
    public const int DomyslnyTimeoutMs = 900;
```
- **Co robi:** Definiuje stałą określającą maksymalny czas oczekiwania na odpowiedź od urządzenia (`900` milisekund = 0,9 sekundy).
- **Jak działa:** Jeśli w ciągu 900 ms urządzenie nie odeśle pakietu zwrotnego, uznajemy próbę za nieudaną (timeout). Wartość 900 ms zapewnia sprawne odświeżanie tabeli w Live Dashboardzie.
- **Odwołania:** Używana jako wartość domyślna parametru w linii 18 oraz jako argument w linii 57.

### Linia 9
*(Pusta linia)* – odstęp wizualny.

### Linia 10
```csharp
    private readonly BazaUrzadzen _baza;
```
- **Co robi:** Deklaruje prywatne pole przechowujące odniesienie (referencję) do obiektu `BazaUrzadzen`.
- **Jak działa:** Dzięki temu polu klasa `MonitorSieci` może wywołać `_baza.ZarejestrujIncydent(...)`, gdy wykryje zmianę stanu urządzenia.

### Linia 11
*(Pusta linia)* – odstęp przed konstruktorem.

### Linie 12–15
```csharp
    public MonitorSieci(BazaUrzadzen baza)
    {
        _baza = baza;
    }
```
- **Co robi:** Konstruktor przyjmujący obiekt `BazaUrzadzen` z `Program.cs` (linia 20) i zapisujący go w polu `_baza`.

### Linia 16
*(Pusta linia)* – odstęp wizualny.

---

## Sekcja 2: Pojedynczy Ping – przeciążenie nr 1 (linie 17–48)

### Linia 17
```csharp
    // Przeciazenie 1: pojedynczy pakiet Ping z parametrem opcjonalnym timeoutMs (wymaganie W7)
```
- **Co robi:** Komentarz wskazujący pierwszą wersję przeciążonej metody `PingujUrzadzenie` oraz użycie parametru opcjonalnego.

### Linia 18
```csharp
    public StatusUrzadzenia PingujUrzadzenie(Urzadzenie urz, int timeoutMs = DomyslnyTimeoutMs)
```
- **Co robi:** Deklaruje metodę wysyłającą **jeden** pakiet ICMP Ping do wskazanego urządzenia `urz` i zwracającą wyznaczony `StatusUrzadzenia`.
- **Jak działa:** Drugi parametr `int timeoutMs = DomyslnyTimeoutMs` jest opcjonalny – możemy wywołać metodę krócej jako `PingujUrzadzenie(urz)` (wtedy przyjmie `900 ms`) albo podać własny limit, np. `PingujUrzadzenie(urz, 2000)`.
- **Odwołania:** Wywoływana w drugim przeciążeniu w linii 57 oraz w `MenuGlowne.cs` (linie 232, 262 i 291).

### Linia 19
```csharp
    {
```
- **Co robi:** Otwiera ciało metody.

### Linia 20
```csharp
        StatusUrzadzenia poprzedniStatus = urz.OstatniStatus;
```
- **Co robi:** Zapamiętuje w zmiennej lokalnej `poprzedniStatus`, jaki stan miało urządzenie **przed** wysłaniem obecnego pakietu Ping.
- **Jak działa:** To kluczowy krok potrzebny później w linii 45 – pozwala porównać stary stan z nowym i stwierdzić, czy właśnie nastąpiła nowa awaria albo powrót do pracy!

### Linia 21
*(Pusta linia)* – odstęp wizualny.

### Linie 22–23
```csharp
        try
        {
```
- **Co robi:** Otwiera blok `try` chroniący program przed wyjątkami sieciowymi (np. `PingException`, odłączony interfejs sieciowy lub zablokowane gniazda ICMP).

### Linie 24–25
```csharp
            using (Ping ping = new Ping())
            {
```
- **Co robi:** Tworzy systemowy obiekt `Ping` w bloku `using`.
- **Jak działa:** Klasa `Ping` korzysta z niskopoziomowych zasobów systemu operacyjnego Windows (uchwytów ICMP). Instrukcja `using` gwarantuje ich natychmiastowe zwolnienie po zakończeniu badania w linii 38.

### Linia 26
```csharp
                PingReply odpowiedz = ping.Send(urz.AdresIp, timeoutMs);
```
- **Co robi:** Wysyła pakiet ICMP Echo Request pod adres tekstowy `urz.AdresIp` (np. `"192.168.1.1"`) i czeka maksymalnie `timeoutMs` milisekund na odpowiedź.
- **Jak działa:** Wynik zapytania (status dostarczenia oraz czas podróży pakietu w obie strony) trafia do obiektu `odpowiedz` typu `PingReply`.

### Linie 27–33
```csharp
                if (odpowiedz.Status == IPStatus.Success)
                {
                    urz.OstatniPingMs = (int)odpowiedz.RoundtripTime;
                    urz.OstatniStatus = urz.OstatniPingMs > urz.ProgSlaMs
                        ? StatusUrzadzenia.WysokiPing
                        : StatusUrzadzenia.Online;
                }
```
- **Co robi:** Obsługuje sytuację, w której urządzenie odpowiedziało na Ping (`IPStatus.Success`):
  - Linia 29: odczytuje czas odpowiedzi w milisekundach `odpowiedz.RoundtripTime` (który w .NET ma typ `long`) i rzutuje go `(int)` do właściwości `urz.OstatniPingMs`.
  - Linie 30–32: porównuje zmierzony czas z indywidualnym progiem SLA urządzenia (`urz.ProgSlaMs`):
    - jeśli `OstatniPingMs > ProgSlaMs` → ustawia żółty stan ostrzegawczy `StatusUrzadzenia.WysokiPing`,
    - w przeciwnym razie (`<= ProgSlaMs`) → ustawia zielony stan prawidłowy `StatusUrzadzenia.Online`.

### Linie 34–37
```csharp
                else
                {
                    UstawStanAwarii(urz);
                }
```
- **Co robi:** Jeśli pakiet nie dotarł (np. `IPStatus.TimedOut` albo `IPStatus.DestinationHostUnreachable`), wywołuje metodę pomocniczą `UstawStanAwarii(urz)` z linii 75.

### Linie 38–39
```csharp
            }
        }
```
- **Co robi:** Linia 38 zamyka blok `using (Ping ...)` (zwalnia obiekt sieciowy), a linia 39 zamyka blok `try`.

### Linie 40–43
```csharp
        catch (Exception)
        {
            UstawStanAwarii(urz);
        }
```
- **Co robi:** Jeśli w trakcie wysyłania pakietu wystąpił jakikolwiek wyjątek systemowy/sieciowy, program nie ulega awarii – przechwytuje go i bezpiecznie oznacza urządzenie jako `Offline` poprzez `UstawStanAwarii(urz)`.

### Linia 44
*(Pusta linia)* – odstęp wizualny.

### Linia 45
```csharp
        SprawdzIZapiszZmianeStanu(urz, poprzedniStatus);
```
- **Co robi:** Przekazuje urządzenie (z ustawionym już nowym statusem) oraz zapamiętany wcześniej `poprzedniStatus` do metody z linii 82, która sprawdza, czy należy zapisać zdarzenie w `awarie.log` i na stosie incydentów.

### Linia 46
```csharp
        return urz.OstatniStatus;
```
- **Co robi:** Zwraca nowo wyznaczony status urządzenia wywołującemu.

### Linia 47
```csharp
    }
```
- **Co robi:** Zamyka pierwsze przeciążenie metody `PingujUrzadzenie`.

### Linia 48
*(Pusta linia)* – odstęp wizualny.

---

## Sekcja 3: Seryjny Ping – przeciążenie nr 2 (linie 49–74)

### Linia 49
```csharp
    // Przeciazenie 2: seryjny Ping (np. 4 pakiety) z obliczeniem sredniego czasu (wymagania W4, W7)
```
- **Co robi:** Komentarz wskazujący drugą wersję metody `PingujUrzadzenie` (przeciążanie metod + parametr `out` + pętla `for`).

### Linia 50
```csharp
    public int PingujUrzadzenie(Urzadzenie urz, int liczbaPakietow, out int sredniPingMs)
```
- **Co robi:** Deklaruje metodę wysyłającą serię `liczbaPakietow` pakietów Ping do jednego urządzenia.
- **Jak działa:** Zwraca jako wartość główną `int` liczbę pakietów, na które otrzymano odpowiedź, a dodatkowo w parametrze wyjściowym `out int sredniPingMs` przekazuje wyliczony średni czas odpowiedzi (w ms).
- **Odwołania:** Wywoływana w `MenuGlowne.PingujPojedynczeLubSeryjne()` (`MenuGlowne.cs`, linia 240).

### Linia 51
```csharp
    {
```
- **Co robi:** Otwiera ciało metody.

### Linie 52–53
```csharp
        int odebrane = 0;
        int sumaCzasow = 0;
```
- **Co robi:** Inicjalizuje dwa liczniki: `odebrane` (ile pakietów wróciło z sukcesem) oraz `sumaCzasow` (suma czasów RTT w ms potrzebna do wyliczenia średniej).

### Linia 54
*(Pusta linia)* – odstęp przed pętlą `for`.

### Linie 55–56
```csharp
        for (int nr = 1; nr <= liczbaPakietow; nr++)
        {
```
- **Co robi:** Pętla `for` wykonująca dokładnie `liczbaPakietow` prób, numerując je czytelnie dla użytkownika od `1` do `liczbaPakietow`.

### Linia 57
```csharp
            StatusUrzadzenia stan = PingujUrzadzenie(urz, DomyslnyTimeoutMs);
```
- **Co robi:** W każdym obrocie pętli wywołuje **pierwsze przeciążenie** `PingujUrzadzenie` z linii 18, unikając powtarzania kodu wysyłania pakietu (zasada DRY – *Don't Repeat Yourself*)!

### Linie 58–63
```csharp
            if (stan != StatusUrzadzenia.Offline)
            {
                odebrane++;
                sumaCzasow += urz.OstatniPingMs;
                Console.WriteLine($"  Pakiet #{nr}: odpowiedz z {urz.AdresIp} czas={urz.OstatniPingMs} ms ({urz.PobierzTekstStatusu()})");
            }
```
- **Co robi:** Jeśli urządzenie odpowiedziało (`Online` lub `WysokiPing`):
  - Linia 60: zwiększa licznik odebranych pakietów o 1,
  - Linia 61: dodaje czas tego pakietu do `sumaCzasow`,
  - Linia 62: wypisuje na ekranie wiersz z numerem pakietu, adresem IP, czasem w ms i statusem tekstowym z `urz.PobierzTekstStatusu()` (`Modele.cs`, linia 118).

### Linie 64–67
```csharp
            else
            {
                PomocnikKonsoli.WypiszKolorowo($"  Pakiet #{nr}: uplynal limit czasu zadania ({urz.AdresIp})", ConsoleColor.Red);
            }
```
- **Co robi:** Jeśli pakiet przepadł (`Offline`), wypisuje na czerwono komunikat o upłynięciu limitu czasu.
- **Odwołania:** `PomocnikKonsoli.WypiszKolorowo` (`PomocnikKonsoli.cs`, linia 130).

### Linia 68
```csharp
            if (nr < liczbaPakietow) Thread.Sleep(250);
```
- **Co robi:** Jeśli to nie był ostatni pakiet w serii, zatrzymuje wątek na `250 ms` (ćwierć sekundy) przed wysłaniem następnego pakietu – dokładnie tak, jak robi to systemowe polecenie `ping`, aby nie zalewać urządzenia pakietami w tej samej milisekundzie.

### Linia 69
```csharp
        }
```
- **Co robi:** Zamyka pętlę `for`.

### Linia 70
*(Pusta linia)* – odstęp wizualny.

### Linie 71–72
```csharp
        sredniPingMs = odebrane > 0 ? sumaCzasow / odebrane : -1;
        return odebrane;
```
- **Co robi:**
  - Linia 71: jeśli odebrano przynajmniej 1 pakiet (`odebrane > 0`), wylicza średnią dzieląc `sumaCzasow / odebrane`; jeśli żaden pakiet nie wrócił (`odebrane == 0`), wpisuje `-1` (zabezpieczenie przed dzieleniem przez zero `DivideByZeroException`!).
  - Linia 72: zwraca liczbę odebranych pakietów.

### Linia 73
```csharp
    }
```
- **Co robi:** Zamyka drugie przeciążenie metody `PingujUrzadzenie`.

### Linia 74
*(Pusta linia)* – odstęp wizualny.

---

## Sekcja 4: Pomocnicze ustawianie awarii i rejestracja zmian stanu (linie 75–105)

### Linie 75–79
```csharp
    private void UstawStanAwarii(Urzadzenie urz)
    {
        urz.OstatniPingMs = -1;
        urz.OstatniStatus = StatusUrzadzenia.Offline;
    }
```
- **Co robi:** Prywatna metoda pomocnicza ustawiająca brak czasu odpowiedzi (`-1`) oraz status `Offline`. Wydzielona, aby nie powtarzać tych dwóch linii w `else` (linia 36) i w `catch` (linia 42).

### Linia 80
*(Pusta linia)* – odstęp wizualny.

### Linia 81
```csharp
    // Rejestruje zdarzenie w awarie.log i na stosie, gdy urzadzenie ulegnie awarii lub wroci do pracy
```
- **Co robi:** Komentarz opisujący logikę detekcji incydentów (element rozszerzony **E5**).

### Linie 82–104
```csharp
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
```
- **Co robi:** Sprawdza, czy zaszła istotna zmiana dostępności urządzenia wymagająca zapisania alertu:
  - **Linia 84 (`if`)**: sprawdza przejście w stan awarii – obecny status jest `Offline` **oraz** poprzedni status **nie był** `Offline` (czyli urządzenie było wcześniej `Online`, `WysokiPing` albo sprawdzane po raz pierwszy `Nieznany`). Dzięki drugiemu warunkowi, gdy urządzenie leży odłączone przez godzinę w Live Dashboardzie, program zapisze jedną awarię w chwili jej wystąpienia, zamiast zaśmiecać `awarie.log` co 3 sekundy tym samym wpisem!
  - **Linie 86–92**: tworzy nowy obiekt `Incydent` z bieżącym czasem `DateTime.Now` i przekazuje go do `_baza.ZarejestrujIncydent(awaria)` (`BazaUrzadzen.cs`, linia 244).
  - **Linia 94 (`else if`)**: sprawdza powrót do pracy po wcześniejszej awarii – poprzedni status był `Offline`, a teraz nie jest `Offline` (urządzenie znów odpowiada).
  - **Linie 96–102**: tworzy obiekt `Incydent` o typie `"POWROT DO PRACY"` zawierający nowy czas pingu i przekazuje go do `_baza.ZarejestrujIncydent(powrot)`.

### Linia 105
```csharp
}
```
- **Co robi:** Zamyka klasę `MonitorSieci` i kończy plik `MonitorSieci.cs`.
