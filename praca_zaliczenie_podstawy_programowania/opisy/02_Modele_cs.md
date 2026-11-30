# Opis linijka po linijce: `Modele.cs` (linie 1–158)

Powiązany plik źródłowy: [Modele.cs](file:///c:/Users/Dawid/Desktop/praca_zaliczenie_podstawy_programowania/NMS_Monitor/Modele.cs)

Ten plik definiuje wszystkie **struktury pojęciowe naszej dziedziny**: dwa typy wyliczeniowe (`enum`), abstrakcyjną klasę bazową `ElementSieci`, dziedziczącą po niej klasę `Urzadzenie` oraz klasę `Incydent`.

---

## Sekcja 1: Przestrzeń nazw i typy wyliczeniowe `enum` (linie 1–19)

### Linia 1
```csharp
namespace NMS_Monitor;
```
- **Co robi:** Przypisuje wszystkie typy z pliku `Modele.cs` do przestrzeni nazw `NMS_Monitor`.
- **Odwołania:** Dzięki temu wszystkie pozostałe pliki projektu mogą bezpośrednio używać typów `KategoriaUrzadzenia`, `StatusUrzadzenia`, `ElementSieci`, `Urzadzenie` i `Incydent`.

### Linia 2
*(Pusta linia)* – odstęp wizualny.

### Linia 3
```csharp
// Typ wyliczeniowy okreslajacy kategorie sprzetu w sieci
```
- **Co robi:** Komentarz opisujący przeznaczenie typu `KategoriaUrzadzenia`.

### Linia 4
```csharp
public enum KategoriaUrzadzenia
```
- **Co robi:** Deklaruje publiczny typ wyliczeniowy (`enum`) o nazwie `KategoriaUrzadzenia` (realizuje wymaganie **W3**).
- **Jak działa:** `enum` to własny typ danych mający ściśle zamkniętą listę nazwanych wartości (pod spodem przechowywanych jako liczby całkowite `int`). Uniemożliwia przypisanie nieistniejącej kategorii.
- **Odwołania:** Używany w klasie `Urzadzenie` (linie 66, 72, 102), w `PomocnikKonsoli.WczytajKategorie()` (`PomocnikKonsoli.cs`, linia 123) oraz jako klucz słownika w `BazaUrzadzen.ObliczKosztyWgKategorii()` (`BazaUrzadzen.cs`, linia 155).

### Linia 5
```csharp
{
```
- **Co robi:** Otwiera listę wartości typu `KategoriaUrzadzenia`.

### Linia 6
```csharp
    Siec = 1,
```
- **Co robi:** Definiuje pierwszą kategorię `Siec` (routery, przełączniki switch, punkty dostępowe Wi-Fi) przypisaną do numeru `1`.
- **Jak działa:** Przypisanie `= 1` sprawia, że gdy użytkownik w menu wpisze cyfrę `1`, możemy ją wprost zamienić rzutowaniem `(KategoriaUrzadzenia)1` na `KategoriaUrzadzenia.Siec` (`PomocnikKonsoli.cs`, linia 127).

### Linia 7
```csharp
    Serwer = 2,
```
- **Co robi:** Definiuje drugą kategorię `Serwer` (serwery plików NAS, bazy danych, serwery kopii zapasowych) o numerze `2`.

### Linia 8
```csharp
    CCTV = 3
```
- **Co robi:** Definiuje trzecią kategorię `CCTV` (kamery IP oraz rejestratory NVR) o numerze `3`. Ostatnia pozycja w `enum` nie wymaga przecinka na końcu.

### Linia 9
```csharp
}
```
- **Co robi:** Zamyka definicję `enum KategoriaUrzadzenia`.

### Linia 10
*(Pusta linia)* – odstęp między typami.

### Linia 11
```csharp
// Typ wyliczeniowy okreslajacy aktualny stan dostepnosci urzadzenia
```
- **Co robi:** Komentarz opisujący drugi typ wyliczeniowy.

### Linia 12
```csharp
public enum StatusUrzadzenia
```
- **Co robi:** Deklaruje typ wyliczeniowy reprezentujący wynik badania ICMP Ping dla urządzenia.
- **Odwołania:** Używany w klasie `Urzadzenie` (linie 69, 90, 120), w `MonitorSieci.cs` (linie 18, 20, 31, 32, 46, 57, 78, 84, 94) oraz do kolorowania statusu w `MenuGlowne.cs` (linie 122–128, 266–268).

### Linia 13
```csharp
{
```
- **Co robi:** Otwiera listę stanów `StatusUrzadzenia`.

### Linia 14
```csharp
    Nieznany = 0,
```
- **Co robi:** Stan początkowy (`0`) dla urządzenia zaraz po wczytaniu z pliku lub dodaniu, zanim jeszcze wysłano do niego pierwszy pakiet Ping.

### Linia 15
```csharp
    Online = 1,
```
- **Co robi:** Stan oznaczający, że urządzenie odpowiedziało na Ping i jego czas odpowiedzi mieści się w dopuszczalnym progu SLA (`OstatniPingMs <= ProgSlaMs`).

### Linia 16
```csharp
    WysokiPing = 2,
```
- **Co robi:** Stan ostrzegawczy: urządzenie odpowiedziało na Ping, ale opóźnienie przekroczyło dopuszczalny próg SLA (`OstatniPingMs > ProgSlaMs`).

### Linia 17
```csharp
    Offline = 3
```
- **Co robi:** Stan awarii: urządzenie nie odpowiedziało w wyznaczonym czasie (timeout) lub wystąpił błąd sieciowy.

### Linia 18
```csharp
}
```
- **Co robi:** Zamyka definicję `enum StatusUrzadzenia`.

### Linia 19
*(Pusta linia)* – odstęp przed klasą bazową.

---

## Sekcja 2: Abstrakcyjna klasa bazowa `ElementSieci` (linie 20–57)

### Linia 20
```csharp
// Klasa bazowa (abstrakcyjna) dla elementow monitorowanych w sieci
```
- **Co robi:** Komentarz informujący o zastosowaniu dziedziczenia (element rozszerzony **E1** oraz wymaganie obiektowości **W12**).

### Linia 21
```csharp
public abstract class ElementSieci
```
- **Co robi:** Deklaruje publiczną klasę abstrakcyjną `ElementSieci`.
- **Jak działa:** Słowo `abstract` oznacza, że jest to klasa ogólna (baza wspólnych cech: ID, nazwa, adres IP). Nie można napisać `new ElementSieci(...)` – można natomiast po niej dziedziczyć (co robi klasa `Urzadzenie` w linii 60) oraz używać jej jako typu zmiennej polimorficznej (`MenuGlowne.cs`, linia 209).

### Linia 22
```csharp
{
```
- **Co robi:** Otwiera ciało klasy `ElementSieci`.

### Linia 23
```csharp
    private int _id;
```
- **Co robi:** Deklaruje prywatne pole przechowujące unikalny numer identyfikacyjny urządzenia.
- **Jak działa:** Modyfikator `private` ukrywa pole przed innymi klasami (hermetyzacja / enkapsulacja). Zgodnie z konwencją C# prywatne pola zaczynamy od podkreślenia `_`. Dostęp z zewnątrz odbywa się wyłącznie przez właściwość `Id` (linie 27–31).

### Linia 24
```csharp
    private string _nazwa = "";
```
- **Co robi:** Deklaruje prywatne pole na nazwę elementu sieci i inicjalizuje je pustym napisem `""` (aby nigdy nie miało wartości `null`).

### Linia 25
```csharp
    private string _adresIp = "";
```
- **Co robi:** Deklaruje prywatne pole na adres IPv4 elementu sieci z wartością początkową `""`.

### Linia 26
*(Pusta linia)* – oddziela pola prywatne od publicznych właściwości.

### Linie 27–31
```csharp
    public int Id
    {
        get { return _id; }
        set { if (value > 0) _id = value; }
    }
```
- **Co robi:** Publiczna właściwość (`property`) `Id` dająca kontrolowany dostęp do prywatnego pola `_id`.
- **Jak działa:**
  - Linia 27: nagłówek właściwości typu `int`.
  - Linia 28 i 31: klamry otwierająca i zamykająca właściwość.
  - Linia 29 (`get`): gdy ktoś odczytuje `urz.Id`, zwracana jest wartość pola `_id`.
  - Linia 30 (`set`): gdy ktoś przypisuje `urz.Id = 5`, liczba `5` trafia pod słowo kluczowe `value`. Warunek `if (value > 0)` chroni obiekt przed ustawieniem ujemnego lub zerowego ID!
- **Odwołania:** Używana w konstruktorze (linia 47), w `PobierzOpis()` (linia 114), przy zapisie CSV i wyszukiwaniu po ID w `BazaUrzadzen.cs` oraz przy rysowaniu tabeli w `MenuGlowne.cs`.

### Linia 32
*(Pusta linia)* – odstęp wizualny.

### Linie 33–37
```csharp
    public string Nazwa
    {
        get { return _nazwa; }
        set { if (!string.IsNullOrWhiteSpace(value)) _nazwa = value.Trim(); }
    }
```
- **Co robi:** Publiczna właściwość `Nazwa` kontrolująca odczyt i zmianę pola `_nazwa`.
- **Jak działa:**
  - Linia 35 (`get`): zwraca aktualną nazwę.
  - Linia 36 (`set`): `!string.IsNullOrWhiteSpace(value)` sprawdza, czy nowy napis nie jest pusty ani złożony z samych spacji. Jeśli jest poprawny, metoda `value.Trim()` obcina zbędne spacje na początku i końcu napisu przed zapisaniem do `_nazwa`.
- **Odwołania:** Odczytywana i modyfikowana m.in. w `MenuGlowne.EdytujIstniejaceUrzadzenie()` (linia 163), `BazaUrzadzen.Wyszukaj()` (linia 94) oraz `MonitorSieci.SprawdzIZapiszZmianeStanu()` (linie 88, 98).

### Linia 38
*(Pusta linia)* – odstęp wizualny.

### Linie 39–43
```csharp
    public string AdresIp
    {
        get { return _adresIp; }
        set { if (!string.IsNullOrWhiteSpace(value)) _adresIp = value.Trim(); }
    }
```
- **Co robi:** Publiczna właściwość `AdresIp` chroniąca pole `_adresIp` przed pustym napisem i białymi znakami po bokach.
- **Odwołania:** Przekazywana bezpośrednio do `ping.Send(urz.AdresIp, ...)` w `MonitorSieci.cs` (linia 26).

### Linia 44
*(Pusta linia)* – odstęp przed konstruktorem.

### Linie 45–50
```csharp
    protected ElementSieci(int id, string nazwa, string adresIp)
    {
        Id = id;
        Nazwa = nazwa;
        AdresIp = adresIp;
    }
```
- **Co robi:** Konstruktor klasy bazowej przyjmujący `id`, `nazwa` oraz `adresIp`.
- **Jak działa:**
  - Słowo `protected` (linia 45) oznacza, że konstruktor może zostać wywołany tylko przez klasę dziedziczącą (u nas przez `: base(id, nazwa, adresIp)` w linii 103).
  - Linie 47–49 przypisują parametry do **właściwości** (`Id`, `Nazwa`, `AdresIp` wielką literą!), dzięki czemu już w momencie tworzenia obiektu uruchamia się walidacja z sekcji `set`!

### Linia 51
*(Pusta linia)* – odstęp przed metodą wirtualną.

### Linia 52
```csharp
    // Metoda wirtualna nadpisywana w klasie pochodnej (polimorfizm)
```
- **Co robi:** Komentarz wskazujący mechanizm polimorfizmu.

### Linie 53–56
```csharp
    public virtual string PobierzOpis()
    {
        return $"{Nazwa} ({AdresIp})";
    }
```
- **Co robi:** Zwraca podstawowy opis tekstowy elementu sieci.
- **Jak działa:** Słowo kluczowe `virtual` pozwala klasom pochodnym zastąpić tę metodę własną, bardziej szczegółową wersją za pomocą słowa `override` (co robimy w klasie `Urzadzenie` w linii 112). Napis `$"..."` to interpolacja stringów wstawiająca wartości właściwości w nawiasach `{}`.

### Linia 57
```csharp
}
```
- **Co robi:** Zamyka klasę abstrakcyjną `ElementSieci`.

### Linia 58
*(Pusta linia)* – odstęp przed klasą `Urzadzenie`.

---

## Sekcja 3: Klasa pochodna `Urzadzenie` (linie 59–128)

### Linia 59
```csharp
// Klasa reprezentujaca pojedyncze urzadzenie sieciowe lub CCTV
```
- **Co robi:** Komentarz opisujący główną klasę modelu.

### Linia 60
```csharp
public class Urzadzenie : ElementSieci
```
- **Co robi:** Deklaruje klasę `Urzadzenie`, która **dziedziczy** (`:`) po klasie `ElementSieci`.
- **Jak działa:** `Urzadzenie` automatycznie posiada `Id`, `Nazwa` oraz `AdresIp` odziedziczone z `ElementSieci`, a poniżej dokłada swoje specyficzne pola (kategorię, próg SLA, koszt, status i ostatni ping).

### Linia 61
```csharp
{
```
- **Co robi:** Otwiera ciało klasy `Urzadzenie`.

### Linie 62–64
```csharp
    public const int MinProgSlaMs = 1;
    public const int MaxProgSlaMs = 5000;
    public const decimal MaxKosztZakupu = 1000000m;
```
- **Co robi:** Definiuje trzy stałe (`const`) określające minimalny i maksymalny dopuszczalny próg SLA (1–5000 ms) oraz maksymalny koszt pojedynczego urządzenia (1 000 000 PLN).
- **Jak działa:**
  - `const` oznacza wartość niezmienną, ustalaną podczas kompilacji (realizuje wymaganie **W3** – brak „magicznych liczb” rozrzuconych po kodzie).
  - Przyrostek `m` na końcu `1000000m` mówi kompilatorowi C#, że ta liczba jest typu dziesiętnego `decimal` (*money*), a nie zwykłym `int` lub `double`.
- **Odwołania:** Używane w sekcjach `set` poniżej (linie 81, 87), przy parsowaniu pliku CSV w `BazaUrzadzen.cs` (linia 212) oraz przy walidacji formularzy w `MenuGlowne.cs` (linie 140–141, 166–167).

### Linia 65
*(Pusta linia)* – odstęp przed polami prywatnymi.

### Linie 66–70
```csharp
    private KategoriaUrzadzenia _kategoria;
    private int _progSlaMs;
    private decimal _kosztZakupu;
    private StatusUrzadzenia _ostatniStatus;
    private int _ostatniPingMs;
```
- **Co robi:** Deklaruje 5 prywatnych pól klasy `Urzadzenie`:
  - Linia 66 (`_kategoria`): kategoria urządzenia (`Siec`, `Serwer` lub `CCTV`).
  - Linia 67 (`_progSlaMs`): maksymalny dopuszczalny czas odpowiedzi Ping w milisekundach (SLA).
  - Linia 68 (`_kosztZakupu`): cena zakupu urządzenia w PLN wyrażona w typie finansowym `decimal` (wymaganie **W3**).
  - Linia 69 (`_ostatniStatus`): wynik ostatniego badania Ping (nie jest zapisywany do pliku CSV, bo jest wyznaczany na żywo w sieci).
  - Linia 70 (`_ostatniPingMs`): czas odpowiedzi z ostatniego badania Ping w ms (`-1` oznacza brak odpowiedzi / jeszcze nie badano).

### Linia 71
*(Pusta linia)* – odstęp przed właściwościami.

### Linie 72–76
```csharp
    public KategoriaUrzadzenia Kategoria
    {
        get { return _kategoria; }
        set { _kategoria = value; }
    }
```
- **Co robi:** Właściwość udostępniająca odczyt i zapis pola `_kategoria`.

### Linia 77
*(Pusta linia)* – odstęp wizualny.

### Linie 78–82
```csharp
    public int ProgSlaMs
    {
        get { return _progSlaMs; }
        set { if (value >= MinProgSlaMs && value <= MaxProgSlaMs) _progSlaMs = value; }
    }
```
- **Co robi:** Właściwość `ProgSlaMs` z walidacją zakresu.
- **Jak działa:** W linii 81 operator logiczny `&&` (*i*) dopuszcza zapis nowej wartości do `_progSlaMs` wyłącznie wtedy, gdy mieści się ona w przedziale od `MinProgSlaMs` (`1`) do `MaxProgSlaMs` (`5000`).

### Linia 83
*(Pusta linia)* – odstęp wizualny.

### Linie 84–88
```csharp
    public decimal KosztZakupu
    {
        get { return _kosztZakupu; }
        set { if (value >= 0 && value <= MaxKosztZakupu) _kosztZakupu = value; }
    }
```
- **Co robi:** Właściwość `KosztZakupu` typu `decimal` pilnująca, aby koszt nie był ujemny ani większy niż `1000000m`.

### Linia 89
*(Pusta linia)* – odstęp wizualny.

### Linie 90–94
```csharp
    public StatusUrzadzenia OstatniStatus
    {
        get { return _ostatniStatus; }
        set { _ostatniStatus = value; }
    }
```
- **Co robi:** Właściwość przechowująca bieżący status dostępności urządzenia (ustawiana przez `MonitorSieci.PingujUrzadzenie` w `MonitorSieci.cs`, linie 30, 78).

### Linia 95
*(Pusta linia)* – odstęp wizualny.

### Linie 96–100
```csharp
    public int OstatniPingMs
    {
        get { return _ostatniPingMs; }
        set { _ostatniPingMs = value; }
    }
```
- **Co robi:** Właściwość przechowująca ostatni zmierzony czas odpowiedzi RTT w milisekundach (ustawiana w `MonitorSieci.cs`, linie 29, 77).

### Linia 101
*(Pusta linia)* – odstęp przed konstruktorem.

### Linie 102–110
```csharp
    public Urzadzenie(int id, string nazwa, string adresIp, KategoriaUrzadzenia kategoria, int progSlaMs, decimal kosztZakupu)
        : base(id, nazwa, adresIp)
    {
        Kategoria = kategoria;
        ProgSlaMs = progSlaMs;
        KosztZakupu = kosztZakupu;
        OstatniStatus = StatusUrzadzenia.Nieznany;
        OstatniPingMs = -1;
    }
```
- **Co robi:** Konstruktor tworzący kompletny obiekt `Urzadzenie`.
- **Jak działa:**
  - Linia 102: przyjmuje 6 parametrów odpowiadających 6 kolumnom w pliku `devices.txt`.
  - Linia 103 (`: base(id, nazwa, adresIp)`): najpierw wywołuje konstruktor klasy bazowej `ElementSieci` (linie 45–50), który ustawia `Id`, `Nazwa` i `AdresIp`.
  - Linie 105–107: ustawia kategorię, próg SLA i koszt zakupu poprzez właściwości.
  - Linie 108–109: ustawia stan początkowy `Nieznany` oraz `OstatniPingMs = -1` (sygnał dla tabeli, aby wypisać `"---"` dopóki nie wykonamy pingu).
- **Odwołania:** Wywoływany przy wczytywaniu pliku CSV (`BazaUrzadzen.cs`, linia 218) oraz przy ręcznym dodawaniu nowego sprzętu (`MenuGlowne.cs`, linia 143).

### Linia 111
*(Pusta linia)* – odstęp wizualny.

### Linie 112–115
```csharp
    public override string PobierzOpis()
    {
        return $"[ID:{Id}] {Nazwa} | Kat: {Kategoria} | IP: {AdresIp} | SLA: {ProgSlaMs} ms | Koszt: {KosztZakupu:F2} PLN";
    }
```
- **Co robi:** Nadpisuje (`override`) wirtualną metodę `PobierzOpis()` z klasy `ElementSieci` (linia 53).
- **Jak działa:** Zwraca pełną wizytówkę urządzenia. Format `:F2` przy `{KosztZakupu:F2}` wymusza wyświetlenie liczby zmiennoprzecinkowej z dokładnie 2 miejscami po przecinku (np. `6500,00 PLN`).
- **Odwołania:** Wywoływana przy potwierdzeniu dodania (`MenuGlowne.cs`, linia 145), edycji (linia 162) oraz polimorficznie po wyszukaniu (linia 211).

### Linia 116
*(Pusta linia)* – odstęp wizualny.

### Linia 117
```csharp
    // Wyrazenie switch zamieniajace enum na czytelny napis w tabeli
```
- **Co robi:** Komentarz wskazujący użycie nowoczesnego wyrażenia `switch` (wymaganie **W4**).

### Linie 118–127
```csharp
    public string PobierzTekstStatusu()
    {
        return OstatniStatus switch
        {
            StatusUrzadzenia.Online => "ONLINE",
            StatusUrzadzenia.WysokiPing => "WYS. PING",
            StatusUrzadzenia.Offline => "OFFLINE",
            _ => "BRAK DANYCH"
        };
    }
```
- **Co robi:** Zamienia wartość wyliczeniową `OstatniStatus` na krótki tekst wyświetlany w ostatniej kolumnie tabeli.
- **Jak działa:**
  - `OstatniStatus switch { ... }` sprawdza wartość właściwości `OstatniStatus`.
  - Strzałka `=>` oznacza *„zwróć ten napis dla danego przypadku”*.
  - Znak podkreślenia `_` w linii 125 to wzorzec domyślny (*discard*, odpowiednik `default:` w klasycznym `switch`) – łapie stan `StatusUrzadzenia.Nieznany` i zwraca `"BRAK DANYCH"`.
- **Odwołania:** Wywoływana w `MenuGlowne.WypiszStatusKolorowo()` (linia 129) oraz w komunikacie pingu seryjnego w `MonitorSieci.cs` (linia 62).

### Linia 128
```csharp
}
```
- **Co robi:** Zamyka klasę `Urzadzenie`.

### Linia 129
*(Pusta linia)* – odstęp przed drugą klasą dziedzinową `Incydent`.

---

## Sekcja 4: Klasa `Incydent` (linie 130–158)

### Linia 130
```csharp
// Drugi rodzaj obiektu w dziedzinie programu: zarejestrowany incydent (awaria lub powrot do pracy)
```
- **Co robi:** Komentarz podkreślający spełnienie warunku z pkt 3.1 PDF (*co najmniej dwa rodzaje obiektów w dziedzinie programu*).

### Linia 131
```csharp
public class Incydent
```
- **Co robi:** Deklaruje klasę `Incydent`, której obiekty trafiają na stos `_stosIncydentow` oraz jako wpisy do pliku `awarie.log`.

### Linia 132
```csharp
{
```
- **Co robi:** Otwiera ciało klasy `Incydent`.

### Linie 133–137
```csharp
    private DateTime _dataZdarzenia;
    private string _nazwaUrzadzenia;
    private string _adresIp;
    private string _typZdarzenia;
    private string _szczegoly;
```
- **Co robi:** Deklaruje 5 prywatnych pól opisujących zdarzenie sieciowe:
  - Linia 133 (`_dataZdarzenia`): dokładna data i godzina wystąpienia zdarzenia w typie `DateTime` (wymaganie **W3**).
  - Linia 134 (`_nazwaUrzadzenia`): nazwa urządzenia, którego dotyczy zdarzenie.
  - Linia 135 (`_adresIp`): adres IPv4 tego urządzenia.
  - Linia 136 (`_typZdarzenia`): kategoria incydentu (`"AWARIA (OFFLINE)"` lub `"POWROT DO PRACY"`).
  - Linia 137 (`_szczegoly`): dodatkowy opis słowny (np. zmierzony czas odpowiedzi po powrocie do pracy).

### Linia 138
*(Pusta linia)* – odstęp przed właściwościami.

### Linie 139–143
```csharp
    public DateTime DataZdarzenia { get { return _dataZdarzenia; } }
    public string NazwaUrzadzenia { get { return _nazwaUrzadzenia; } }
    public string AdresIp { get { return _adresIp; } }
    public string TypZdarzenia { get { return _typZdarzenia; } }
    public string Szczegoly { get { return _szczegoly; } }
```
- **Co robi:** Publiczne właściwości **tylko do odczytu** (posiadają wyłącznie sekcję `get`, bez `set`).
- **Jak działa:** Ponieważ historyczny wpis w dzienniku awarii nie powinien być zmieniany po utworzeniu, właściwości pozwalają odczytać dane incydentu, ale blokują ich nadpisanie z zewnątrz.

### Linia 144
*(Pusta linia)* – odstęp przed konstruktorem.

### Linie 145–152
```csharp
    public Incydent(DateTime dataZdarzenia, string nazwaUrzadzenia, string adresIp, string typZdarzenia, string szczegoly)
    {
        _dataZdarzenia = dataZdarzenia;
        _nazwaUrzadzenia = nazwaUrzadzenia;
        _adresIp = adresIp;
        _typZdarzenia = typZdarzenia;
        _szczegoly = szczegoly;
    }
```
- **Co robi:** Konstruktor klasy `Incydent` zapisujący wszystkie 5 informacji o zdarzeniu do prywatnych pól obiektu.
- **Odwołania:** Wywoływany w `MonitorSieci.SprawdzIZapiszZmianeStanu()` (`MonitorSieci.cs`, linie 86–91 oraz 96–101), gdzie jako pierwszy argument przekazywane jest `DateTime.Now`.

### Linia 153
*(Pusta linia)* – odstęp przed metodą formatującą.

### Linie 154–157
```csharp
    public string FormatujWpisLogu()
    {
        return $"[{_dataZdarzenia:yyyy-MM-dd HH:mm:ss}] {_typZdarzenia} | {_nazwaUrzadzenia} ({_adresIp}) - {_szczegoly}";
    }
```
- **Co robi:** Buduje gotowy, sformatowany wiersz tekstu dla dziennika zdarzeń.
- **Jak działa:** Format daty `:yyyy-MM-dd HH:mm:ss` zamienia obiekt `DateTime` na czytelny zapis rok-miesiąc-dzień godzina:minuta:sekunda (np. `[2026-11-30 09:07:37]`), używając formatu 24-godzinnego (`HH`).
- **Odwołania:** Wywoływana przy zapisie do pliku `awarie.log` w `BazaUrzadzen.ZarejestrujIncydent()` (`BazaUrzadzen.cs`, linia 251) oraz przy wyświetlaniu alertów na ekranie w `MenuGlowne.cs` (linie 301 i 349).

### Linia 158
```csharp
}
```
- **Co robi:** Zamyka klasę `Incydent` i kończy plik `Modele.cs`.
