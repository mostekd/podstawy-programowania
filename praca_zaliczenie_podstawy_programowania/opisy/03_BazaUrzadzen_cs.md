# Opis linijka po linijce: `BazaUrzadzen.cs` (linie 1–259)

Powiązany plik źródłowy: [BazaUrzadzen.cs](file:///c:/Users/Dawid/Desktop/praca_zaliczenie_podstawy_programowania/NMS_Monitor/BazaUrzadzen.cs)

Klasa `BazaUrzadzen` to **warstwa danych i logiki obliczeniowej (repozytorium)**: zarządza listą urządzeń `List<Urzadzenie>`, stosem incydentów `Stack<Incydent>`, słownikiem kategorii `Dictionary`, operacjami CRUD, własnymi algorytmami sortowania i statystyk oraz odczytem/zapisem plików `devices.txt` i `awarie.log`.

---

## Sekcja 1: Importy, stałe, pola i konstruktor (linie 1–24)

### Linia 1
```csharp
using System.Globalization;
```
- **Co robi:** Importuje przestrzeń nazw `System.Globalization`.
- **Jak działa:** Udostępnia klasy `CultureInfo` oraz `NumberStyles`, dzięki którym możemy zapisywać i odczytywać kwoty `decimal` z uniwersalną kropką dziesiętną (`InvariantCulture`) niezależnie od ustawień języka w systemie Windows.
- **Odwołania:** Używana w liniach 213 i 231 (wymaganie **W10**).

### Linia 2
*(Pusta linia)* – odstęp wizualny.

### Linia 3
```csharp
namespace NMS_Monitor;
```
- **Co robi:** Włącza plik do przestrzeni nazw `NMS_Monitor`.

### Linia 4
*(Pusta linia)* – odstęp wizualny.

### Linia 5
```csharp
// Klasa zarzadzajaca kolekcjami urzadzen, stosem incydentow oraz zapisem do plikow
```
- **Co robi:** Komentarz opisujący odpowiedzialność klasy `BazaUrzadzen`.

### Linia 6
```csharp
public class BazaUrzadzen
```
- **Co robi:** Deklaruje publiczną klasę `BazaUrzadzen`.
- **Odwołania:** Jej instancja `baza` jest tworzona w `Program.cs` (linia 17) i przekazywana do `MonitorSieci` oraz `MenuGlowne`.

### Linia 7
```csharp
{
```
- **Co robi:** Otwiera ciało klasy `BazaUrzadzen` (zamykane w linii 259).

### Linie 8–10
```csharp
    public const string DomyslnyPlikUrzadzen = "devices.txt";
    public const string DomyslnyPlikLogow = "awarie.log";
    public const char SeparatorCsv = ';';
```
- **Co robi:** Definiuje trzy publiczne stałe (`const`):
  - Linia 8: domyślna nazwa pliku CSV z urządzeniami (`"devices.txt"`).
  - Linia 9: domyślna nazwa pliku tekstowego dziennika awarii (`"awarie.log"`).
  - Linia 10: pojedynczy znak (`char` w pojedynczym cudzysłowie `' '`) oddzielający kolumny w pliku CSV – średnik `';'`.
- **Odwołania:** Linie 8–9 są używane w `Program.cs` (linie 13 i 15). Linia 10 (`SeparatorCsv`) jest używana przy parsowaniu i zapisie CSV poniżej (linie 205, 232) oraz w walidacji tekstu w `PomocnikKonsoli.cs` (linie 18–19).

### Linia 11
*(Pusta linia)* – odstęp wizualny.

### Linie 12–15
```csharp
    private readonly List<Urzadzenie> _urzadzenia = [];
    private readonly Stack<Incydent> _stosIncydentow = new Stack<Incydent>();
    private readonly string _sciezkaPliku;
    private readonly string _sciezkaLogow;
```
- **Co robi:** Deklaruje prywatne pola przechowujące stan repozytorium (wymaganie **W5**):
  - Linia 12: `_urzadzenia` – dynamiczna lista wszystkich obiektów klasy `Urzadzenie` (z `Modele.cs`). Zapis `= []` to nowoczesne wyrażenie kolekcji z C# (odpowiednik `= new List<Urzadzenie>()`).
  - Linia 13: `_stosIncydentow` – stos typu `Stack<Incydent>` działający w porządku **LIFO** (*Last-In, First-Out* – najnowsze zdarzenia lądują na górze stosu).
  - Linia 14: `_sciezkaPliku` – ścieżka do pliku `devices.txt` na dysku.
  - Linia 15: `_sciezkaLogow` – ścieżka do pliku `awarie.log` na dysku.
- **Jak działa słowo `readonly`:** Oznacza, że referencji do samej listy/stosu ani ścieżek plików nie można później podmienić po zakończeniu konstruktora (natomiast zawartość listy `_urzadzenia` i stosu `_stosIncydentow` można normalnie modyfikować przez `.Add`, `.Remove`, `.Push`).

### Linia 16
*(Pusta linia)* – odstęp wizualny.

### Linia 17
```csharp
    public int LiczbaUrzadzen { get { return _urzadzenia.Count; } }
```
- **Co robi:** Właściwość tylko do odczytu zwracająca aktualną liczbę urządzeń na liście (`_urzadzenia.Count`).
- **Odwołania:** Wyświetlana w nagłówku menu (`MenuGlowne.cs`, linia 37) oraz sprawdzana przed edycją/usuwaniem/pingowaniem (`MenuGlowne.cs`, linie 152, 177, 219).

### Linia 18
*(Pusta linia)* – odstęp przed konstruktorem.

### Linie 19–23
```csharp
    public BazaUrzadzen(string sciezkaPliku, string sciezkaLogow)
    {
        _sciezkaPliku = sciezkaPliku;
        _sciezkaLogow = sciezkaLogow;
    }
```
- **Co robi:** Konstruktor zapisujący przekazane z `Program.cs` ścieżki plików do prywatnych pól `_sciezkaPliku` oraz `_sciezkaLogow`.

### Linia 24
*(Pusta linia)* – odstęp wizualny.

---

## Sekcja 2: Pobieranie kolekcji i obsługa CRUD (linie 25–105)

### Linia 25
```csharp
    // Zwraca kopie listy, aby chronic prywatna kolekcje przed przypadkowa zmiana z zewnatrz
```
- **Co robi:** Komentarz wyjaśniający ochronę hermetyzacji kolekcji (częste pytanie na obronie z pkt 9.2 PDF!).

### Linie 26–29
```csharp
    public List<Urzadzenie> PobierzWszystkie()
    {
        return new List<Urzadzenie>(_urzadzenia);
    }
```
- **Co robi:** Zwraca nową listę zawierającą wszystkie aktualne urządzenia.
- **Jak działa:** Konstruktor `new List<Urzadzenie>(_urzadzenia)` kopiuje elementy z prywatnej listy `_urzadzenia` do świeżej listy. Gdybyśmy napisali samo `return _urzadzenia;`, to kod z zewnątrz mógłby wywołać `.Clear()` i skasować naszą bazę bez wiedzy klasy `BazaUrzadzen`!
- **Odwołania:** Używana w `MenuGlowne.cs` (linie 79, 151, 176, 218, 248, 279).

### Linia 30
*(Pusta linia)* – odstęp wizualny.

### Linia 31
```csharp
    // Pobiera najnowsze incydenty ze stosu LIFO (parametr opcjonalny W7)
```
- **Co robi:** Komentarz wskazujący użycie stosu `Stack` (W5) i parametru opcjonalnego (W7).

### Linie 32–43
```csharp
    public List<Incydent> PobierzOstatnieIncydenty(int limit = 10)
    {
        List<Incydent> wynik = [];
        int licznik = 0;
        foreach (Incydent inc in _stosIncydentow)
        {
            if (licznik >= limit) break;
            wynik.Add(inc);
            licznik++;
        }
        return wynik;
    }
```
- **Co robi:** Pobiera do `limit` najnowszych incydentów ze stosu bez usuwania ich ze stosu.
- **Jak działa krok po kroku:**
  - Linia 32: `int limit = 10` to parametr domyślny (opcjonalny) – wywołanie `PobierzOstatnieIncydenty()` pobierze max 10 wpisów, a `PobierzOstatnieIncydenty(5)` pobierze max 5 wpisów.
  - Linia 34: tworzy pustą listę wynikową `wynik`.
  - Linia 35: ustawia licznik pobranych elementów na `0`.
  - Linia 36: pętla `foreach` po `Stack<Incydent>` automatycznie przegląda elementy **od szczytu stosu w dół** (czyli od najświeższego incydentu do najstarszego!).
  - Linia 38: `if (licznik >= limit) break;` – gdy zebraliśmy już żądaną liczbę wpisów, `break` przerywa pętlę `foreach`.
  - Linie 39–40: dopisuje incydent do listy `wynik` i zwiększa `licznik` o 1 (`++`).
  - Linia 42: zwraca gotową listę.
- **Odwołania:** Wywoływana w Live Dashboardzie (`MenuGlowne.cs`, linia 298 z argumentem `5`) oraz w raporcie awarii (`MenuGlowne.cs`, linia 344 z argumentem `10`).

### Linia 44
*(Pusta linia)* – odstęp wizualny.

### Linie 45–53
```csharp
    public int WygenerujNoweId()
    {
        int maxId = 0;
        foreach (Urzadzenie u in _urzadzenia)
        {
            if (u.Id > maxId) maxId = u.Id;
        }
        return maxId + 1;
    }
```
- **Co robi:** Wyznacza kolejny wolny numer `Id` dla nowo dodawanego urządzenia.
- **Jak działa:**
  - Linia 47: zakłada startowo `maxId = 0` (gdy baza jest pusta, zwróci `0 + 1 = 1`).
  - Linie 48–51: przegląda każde urządzenie `u` i jeśli jego `u.Id` jest większe od dotychczasowego `maxId`, zapamiętuje je.
  - Linia 52: zwraca wartość o `1` większą od największego znalezionego ID.
- **Odwołania:** Wywoływana w `MenuGlowne.DodajNoweUrzadzenie()` (`MenuGlowne.cs`, linia 136).

### Linia 54
*(Pusta linia)* – odstęp wizualny.

### Linie 55–59
```csharp
    public void Dodaj(Urzadzenie nowe)
    {
        _urzadzenia.Add(nowe);
        ZapiszDoPliku();
    }
```
- **Co robi:** Dodaje nowe urządzenie na koniec listy `_urzadzenia` (linia 57) i natychmiast utrwala całą bazę na dysku w pliku `devices.txt` wywołując `ZapiszDoPliku()` (linia 58).
- **Odwołania:** Wywoływana w `MenuGlowne.DodajNoweUrzadzenie()` (`MenuGlowne.cs`, linia 144); wywołuje `ZapiszDoPliku()` z linii 223.

### Linia 60
*(Pusta linia)* – odstęp wizualny.

### Linia 61
```csharp
    // Wyszukiwanie po ID z uzyciem parametru wyjsciowego out (wymaganie W7)
```
- **Co robi:** Komentarz opisujący użycie słowa kluczowego `out`.

### Linie 62–74
```csharp
    public bool TryZnajdzPoId(int id, out Urzadzenie znalezione)
    {
        foreach (Urzadzenie u in _urzadzenia)
        {
            if (u.Id == id)
            {
                znalezione = u;
                return true;
            }
        }
        znalezione = null;
        return false;
    }
```
- **Co robi:** Szuka urządzenia o podanym numerze `id` (wzorzec `Try...` znany z `int.TryParse`).
- **Jak działa:**
  - Linia 62: zwraca `bool` (`true` gdy znaleziono, `false` gdy nie ma takiego ID) oraz przekazuje znaleziony obiekt przez parametr wyjściowy `out Urzadzenie znalezione`.
  - Linie 64–71: pętla `foreach` sprawdza kolejno każde urządzenie `u`. Gdy `u.Id == id`, przypisuje obiekt pod `znalezione = u;` i od razu kończy metodę zwracając `true`.
  - Linie 72–73: jeśli pętla przejrzała całą listę i nie znalazła ID, przepis C# wymaga przypisania wartości do parametru `out` przed wyjściem – wpisujemy `znalezione = null;` i zwracamy `false`.
- **Odwołania:** Używana w linii 78 poniżej (`UsunPoId`) oraz w `MenuGlowne.cs` przy edycji (linia 155), usuwaniu (linia 180) i pingu pojedynczym (linia 222).

### Linia 75
*(Pusta linia)* – odstęp wizualny.

### Linie 76–85
```csharp
    public bool UsunPoId(int id)
    {
        if (TryZnajdzPoId(id, out Urzadzenie doUsuniecia))
        {
            _urzadzenia.Remove(doUsuniecia);
            ZapiszDoPliku();
            return true;
        }
        return false;
    }
```
- **Co robi:** Usuwa z bazy urządzenie o podanym `id` i aktualizuje plik CSV.
- **Jak działa:**
  - Linia 78: wywołuje `TryZnajdzPoId` z linii 62. Jeśli zwróci `true`, zmienna `doUsuniecia` zawiera szukany obiekt.
  - Linia 80: `_urzadzenia.Remove(doUsuniecia)` usuwa ten obiekt z listy.
  - Linia 81: zapisuje zaktualizowaną listę do pliku `devices.txt`.
  - Linie 82 i 84: zwraca `true` jeśli usunięto lub `false` jeśli nie znaleziono takiego ID.
- **Odwołania:** Wywoływana w `MenuGlowne.UsunWybraneUrzadzenie()` (`MenuGlowne.cs`, linia 191).

### Linia 86
*(Pusta linia)* – odstęp wizualny.

### Linie 87–104
```csharp
    public List<Urzadzenie> Wyszukaj(string fraza)
    {
        List<Urzadzenie> pasujace = [];
        string szukana = fraza.Trim().ToLower();

        foreach (Urzadzenie u in _urzadzenia)
        {
            bool wNazwie = u.Nazwa.ToLower().Contains(szukana);
            bool wIp = u.AdresIp.ToLower().Contains(szukana);
            bool wKategorii = u.Kategoria.ToString().ToLower().Contains(szukana);

            if (wNazwie || wIp || wKategorii)
            {
                pasujace.Add(u);
            }
        }
        return pasujace;
    }
```
- **Co robi:** Wyszukuje wszystkie urządzenia zawierające wpisaną frazę w nazwie, adresie IP lub kategorii.
- **Jak działa krok po kroku:**
  - Linia 89: tworzy pustą listę wyników `pasujace`.
  - Linia 90: obcina spacje (`.Trim()`) i zamienia szukaną frazę na małe litery (`.ToLower()`), aby wielkość liter nie miała znaczenia (np. `"cctv"` znajdzie `"CCTV"`).
  - Linie 92–102: dla każdego urządzenia `u` sprawdza metodą `.Contains(szukana)` trzy pola (po zamianie ich na małe litery):
    - Linia 94: nazwę urządzenia,
    - Linia 95: adres IP (np. wpisanie `"192.168.1."` znajdzie całą podsieć!),
    - Linia 96: tekstową nazwę kategorii `enum` (`u.Kategoria.ToString()`).
  - Linia 98: operator `||` (*lub*) sprawia, że wystarczy trafienie w **którymkolwiek** z trzech pól, aby dodać urządzenie do `pasujace` (linia 100).
  - Linia 103: zwraca listę pasujących urządzeń.
- **Odwołania:** Wywoływana w `MenuGlowne.WyszukajWBazie()` (`MenuGlowne.cs`, linia 204).

### Linia 105
*(Pusta linia)* – odstęp przed sekcją algorytmów.

---

## Sekcja 3: Własne algorytmy i słownik `Dictionary` (linie 106–170)

### Linia 106
```csharp
    // Wlasny algorytm (wymaganie W6): Sortowanie babelkowe wg kosztu zakupu - zlozonosc O(n^2)
```
- **Co robi:** Komentarz wskazujący własny algorytm sortowania bez użycia gotowych metod bibliotecznych (wymaganie **W6**).

### Linie 107–132
```csharp
    public List<Urzadzenie> SortujWgKosztu(bool rosnaco = true)
    {
        List<Urzadzenie> kopia = new List<Urzadzenie>(_urzadzenia);
        int n = kopia.Count;

        for (int i = 0; i < n - 1; i++)
        {
            bool czyZamieniono = false;
            for (int j = 0; j < n - 1 - i; j++)
            {
                bool warunek = rosnaco
                    ? kopia[j].KosztZakupu > kopia[j + 1].KosztZakupu
                    : kopia[j].KosztZakupu < kopia[j + 1].KosztZakupu;

                if (warunek)
                {
                    Urzadzenie temp = kopia[j];
                    kopia[j] = kopia[j + 1];
                    kopia[j + 1] = temp;
                    czyZamieniono = true;
                }
            }
            if (!czyZamieniono) break;
        }
        return kopia;
    }
```
- **Co robi:** Sortuje kopię listy urządzeń według pola `KosztZakupu` rosnąco (`rosnaco = true`) lub malejąco (`rosnaco = false`).
- **Jak działa linia po linii:**
  - Linia 109: tworzy kopię listy `_urzadzenia`, aby sortowanie widoku nie zmieniało oryginalnej kolejności ID w pliku `devices.txt`.
  - Linia 110: zapisuje liczbę elementów w zmiennej `n`.
  - Linia 112: zewnętrzna pętla `for` wykonuje maksymalnie `n - 1` przebiegów po liście.
  - Linia 114: na początku każdego przebiegu ustawia flagę `czyZamieniono = false`.
  - Linia 115: wewnętrzna pętla `for` porównuje sąsiednie pary `kopia[j]` oraz `kopia[j + 1]`. Zakres kończy się na `n - 1 - i`, ponieważ po każdym `i`-tym przebiegu `i` ostatnich elementów znajduje się już na swoich ostatecznych miejscach!
  - Linie 117–119: operator trójargumentowy `warunek ? wartoscDlaTrue : wartoscDlaFalse`:
    - gdy sortujemy rosnąco (`rosnaco == true`), zamieniamy miejscami wtedy, gdy lewy element jest **droższy** od prawego (`>`),
    - gdy sortujemy malejąco (`rosnaco == false`), zamieniamy wtedy, gdy lewy jest **tańszy** od prawego (`<`).
  - Linie 121–127: jeśli elementy są w złej kolejności (`if (warunek)`), wykonuje klasyczną zamianę dwóch zmiennych przez zmienną tymczasową `temp` (linie 123–125) i odnotowuje `czyZamieniono = true;` (linia 126).
  - Linia 129: jeśli przez cały przebieg wewnętrzny nie zamieniono ani jednej pary (`!czyZamieniono`), oznacza to, że lista jest już w 100% posortowana – `break` natychmiast kończy pętlę zewnętrzną (optymalizacja przypadku optymistycznego do $O(n)$).
  - Linia 131: zwraca posortowaną listę `kopia`.
- **Odwołania:** Wywoływana w `MenuGlowne.PokazBazeUrzadzen()` (`MenuGlowne.cs`, linia 88).

### Linia 133
*(Pusta linia)* – odstęp wizualny.

### Linia 134
```csharp
    // Wlasny algorytm statystyczny O(n) zwracajacy krotke (wymagania W6 oraz W7)
```
- **Co robi:** Komentarz opisujący drugi własny algorytm oraz zwracanie krotki (*tuple*).

### Linie 135–152
```csharp
    public (decimal Suma, decimal Srednia, decimal Min, decimal Max) ObliczStatystykiKosztow()
    {
        if (_urzadzenia.Count == 0) return (0m, 0m, 0m, 0m);

        decimal suma = 0m;
        decimal min = _urzadzenia[0].KosztZakupu;
        decimal max = _urzadzenia[0].KosztZakupu;

        foreach (Urzadzenie u in _urzadzenia)
        {
            suma += u.KosztZakupu;
            if (u.KosztZakupu < min) min = u.KosztZakupu;
            if (u.KosztZakupu > max) max = u.KosztZakupu;
        }

        decimal srednia = suma / _urzadzenia.Count;
        return (suma, srednia, min, max);
    }
```
- **Co robi:** Oblicza naraz cztery statystyki finansowe sprzętu bez używania gotowych metod LINQ (`Sum`, `Average`, `Min`, `Max`).
- **Jak działa krok po kroku:**
  - Linia 135: typem zwracanym metody jest nazwana **krotka** `(decimal Suma, decimal Srednia, decimal Min, decimal Max)` – pozwala zwrócić aż 4 wartości naraz z jednej metody!
  - Linia 137: zabezpieczenie przed dzieleniem przez zero i pustą listą – jeśli baza jest pusta (`Count == 0`), od razu zwraca same zera `(0m, 0m, 0m, 0m)`.
  - Linie 139–141: inicjalizuje `suma = 0m`, a początkowe wartości `min` i `max` ustawia na koszt pierwszego urządzenia z listy (`_urzadzenia[0].KosztZakupu`).
  - Linie 143–148: pojedyncza pętla `foreach` przechodzi przez listę w czasie $O(n)$, dodając koszt do `suma` (linia 145) i aktualizując `min` (linia 146) oraz `max` (linia 147), gdy trafi na tańsze lub droższe urządzenie.
  - Linia 150: dzieli łączną kwotę `suma` przez liczbę urządzeń `_urzadzenia.Count`, uzyskując średnią.
  - Linia 151: pakuje wszystkie 4 obliczone wyniki w nawias krotki i zwraca je wywołującemu.
- **Odwołania:** Wywoływana w `MenuGlowne.PokazRaportIAwarie()` (`MenuGlowne.cs`, linia 330).

### Linia 153
*(Pusta linia)* – odstęp wizualny.

### Linia 154
```csharp
    // Agregacja kosztow sprzetu z wykorzystaniem slownika Dictionary (wymaganie W5)
```
- **Co robi:** Komentarz opisujący użycie kolekcji `Dictionary<K,V>`.

### Linie 155–169
```csharp
    public Dictionary<KategoriaUrzadzenia, decimal> ObliczKosztyWgKategorii()
    {
        Dictionary<KategoriaUrzadzenia, decimal> zestawienie = new Dictionary<KategoriaUrzadzenia, decimal>
        {
            { KategoriaUrzadzenia.Siec, 0m },
            { KategoriaUrzadzenia.Serwer, 0m },
            { KategoriaUrzadzenia.CCTV, 0m }
        };

        foreach (Urzadzenie u in _urzadzenia)
        {
            zestawienie[u.Kategoria] += u.KosztZakupu;
        }
        return zestawienie;
    }
```
- **Co robi:** Oblicza łączną wartość sprzętu osobno dla każdej z trzech kategorii (`Siec`, `Serwer`, `CCTV`).
- **Jak działa:**
  - Linie 157–162: tworzy słownik `zestawienie`, w którym kluczem jest `KategoriaUrzadzenia`, a wartością `decimal`, i od razu inicjalizuje wszystkie 3 kategorie kwotą startową `0m`.
  - Linie 164–167: przegląda urządzenia pętlą `foreach` i w linii 166 odwołuje się po kluczu `zestawienie[u.Kategoria]`, dodając (`+=`) koszt danego urządzenia do właściwej szufladki słownika.
  - Linia 168: zwraca wypełniony słownik.
- **Odwołania:** Wywoływana w `MenuGlowne.PokazRaportIAwarie()` (`MenuGlowne.cs`, linia 337).

### Linia 170
*(Pusta linia)* – odstęp przed sekcją obsługi plików.

---

## Sekcja 4: Odczyt i zapis plików `devices.txt` oraz `awarie.log` (linie 171–259)

### Linia 171
```csharp
    // Odczyt bazy urzadzen z pliku CSV przy starcie programu (wymagania W9, W10)
```
- **Co robi:** Komentarz opisujący wczytywanie danych z obsługą wyjątków i uszkodzonych linii.

### Linie 172–200
```csharp
    public void WczytajZPliku()
    {
        _urzadzenia.Clear();
        if (!File.Exists(_sciezkaPliku)) return;

        int pominiete = 0;
        try
        {
            using (StreamReader czytnik = new StreamReader(_sciezkaPliku))
            {
                string linia;
                while ((linia = czytnik.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(linia) || linia.StartsWith("Id;")) continue;

                    if (ParsujLinieUrzadzenia(linia, out Urzadzenie wczytane))
                        _urzadzenia.Add(wczytane);
                    else
                        pominiete++;
                }
            }
            if (pominiete > 0)
                PomocnikKonsoli.WypiszKolorowo($"Uwaga: pominieto {pominiete} uszkodzonych linii w pliku {_sciezkaPliku}.", ConsoleColor.Yellow);
        }
        catch (Exception ex)
        {
            PomocnikKonsoli.WypiszKolorowo($"Blad odczytu pliku danych: {ex.Message}", ConsoleColor.Red);
        }
    }
```
- **Co robi:** Bezpiecznie wczytuje zawartość pliku CSV `devices.txt` do listy `_urzadzenia`.
- **Jak działa linia po linii:**
  - Linia 174: czyści listę `_urzadzenia` przed wczytaniem (gdyby metoda była wywołana ponownie, rekordy się nie zdublują).
  - Linia 175: `if (!File.Exists(_sciezkaPliku)) return;` – jeśli plik nie istnieje przy pierwszym uruchomieniu, spokojnie przerywa metodę bez rzucania błędu (wymaganie **W10**).
  - Linia 177: licznik `pominiete` zlicza ewentualne uszkodzone linie w pliku.
  - Linia 178 i 196–199: blok `try...catch (Exception ex)` przechwytuje błędy dostępu do dysku (np. zablokowany plik, brak uprawnień) i wypisuje czytelny komunikat po polsku zamiast awaryjnego wyłączenia programu (wymaganie **W9**).
  - Linia 180: `using (StreamReader czytnik = new StreamReader(_sciezkaPliku))` otwiera strumień do czytania tekstu z pliku. Słowo `using` gwarantuje automatyczne zamknięcie pliku po wyjściu z klamry w linii 192.
  - Linie 182–183: pętla `while ((linia = czytnik.ReadLine()) != null)` czyta kolejne wiersze pliku aż do końca pliku (gdy `ReadLine()` zwróci `null`).
  - Linia 185: pomija (`continue` – przejdź do następnego obrotu pętli) puste wiersze oraz ewentualny wiersz nagłówkowy zaczynający się od `"Id;"`.
  - Linie 187–190: przekazuje wiersz do metody `ParsujLinieUrzadzenia` (linia 202). Jeśli wiersz jest poprawny, dodaje obiekt `wczytane` do `_urzadzenia`; jeśli uszkodzony, zwiększa `pominiete++`.
  - Linie 193–194: jeśli natrafiono na uszkodzone wiersze, wyświetla żółte ostrzeżenie przy użyciu `PomocnikKonsoli.WypiszKolorowo`.
- **Odwołania:** Wywoływana przy starcie w `Program.cs` (linia 18); wywołuje `ParsujLinieUrzadzenia` (linia 202) oraz `PomocnikKonsoli.WypiszKolorowo` (`PomocnikKonsoli.cs`, linia 130).

### Linia 201
*(Pusta linia)* – odstęp wizualny.

### Linie 202–220
```csharp
    private bool ParsujLinieUrzadzenia(string linia, out Urzadzenie urzadzenie)
    {
        urzadzenie = null;
        string[] pola = linia.Split(SeparatorCsv);
        if (pola.Length != 6) return false;

        bool okId = int.TryParse(pola[0].Trim(), out int id) && id > 0;
        string nazwa = pola[1].Trim();
        bool okIp = PomocnikKonsoli.WalidujAdresIp(pola[2].Trim(), out _);
        bool okKat = Enum.TryParse(pola[3].Trim(), true, out KategoriaUrzadzenia kat) && Enum.IsDefined(typeof(KategoriaUrzadzenia), kat);
        bool okSla = int.TryParse(pola[4].Trim(), out int sla) && sla >= Urzadzenie.MinProgSlaMs && sla <= Urzadzenie.MaxProgSlaMs;
        bool okKoszt = decimal.TryParse(pola[5].Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal koszt) && koszt >= 0;

        if (!okId || string.IsNullOrWhiteSpace(nazwa) || !okIp || !okKat || !okSla || !okKoszt)
            return false;

        urzadzenie = new Urzadzenie(id, nazwa, pola[2].Trim(), kat, sla, koszt);
        return true;
    }
```
- **Co robi:** Zamienia pojedynczą linijkę tekstu z pliku CSV (np. `"1;Serwer-Lokalny-NMS;127.0.0.1;Serwer;10;6500.00"`) na gotowy obiekt klasy `Urzadzenie` (wymaganie **W8**).
- **Jak działa linia po linii:**
  - Linia 204: domyślnie ustawia parametr wyjściowy `urzadzenie = null;`.
  - Linia 205: `linia.Split(SeparatorCsv)` tnie tekst w miejscach średnika `';'` na tablicę napisów `pola`.
  - Linia 206: sprawdza, czy linia ma dokładnie 6 kolumn (`pola[0]` do `pola[5]`); jeśli mniej lub więcej, zwraca `false`.
  - Linia 208: parsuje kolumnę 0 (`Id`) przez `int.TryParse` i sprawdza, czy `id > 0`.
  - Linia 209: pobiera kolumnę 1 (`Nazwa`) bez białych znaków po bokach.
  - Linia 210: sprawdza poprawność adresu IPv4 z kolumny 2 wywołując `PomocnikKonsoli.WalidujAdresIp(..., out _)`. Znak `out _` (*discard*) oznacza: *„nie potrzebuję tu tekstu komunikatu błędu, interesuje mnie tylko wynik `true`/`false`”*.
  - Linia 211: `Enum.TryParse(..., true, out kat)` parsuje tekst kategorii (`"Siec"`, `"Serwer"`, `"CCTV"`) bez rozróżniania wielkości liter (`true`), a `Enum.IsDefined` upewnia się, że nikt nie wpisał w pliku nieistniejącej liczby np. `99`.
  - Linia 212: parsuje próg SLA z kolumny 4 i sprawdza przedział `1..5000` z klasy `Urzadzenie`.
  - Linia 213: parsuje koszt zakupu z kolumny 5 jako `decimal` przy użyciu `CultureInfo.InvariantCulture` (kropka dziesiętna).
  - Linie 215–216: jeśli **którykolwiek** z 6 warunków się nie powiódł, zwraca `false`.
  - Linie 218–219: gdy wszystkie 6 kolumn są poprawne, tworzy `new Urzadzenie(...)` i zwraca `true`.

### Linia 221
*(Pusta linia)* – odstęp wizualny.

### Linia 222
```csharp
    // Trwaly zapis wszystkich urzadzen w formacie CSV z uzyciem InvariantCulture (wymaganie W10)
```
- **Co robi:** Komentarz opisujący zapis do pliku `devices.txt`.

### Linie 223–241
```csharp
    public void ZapiszDoPliku()
    {
        try
        {
            using (StreamWriter zapis = new StreamWriter(_sciezkaPliku, false))
            {
                foreach (Urzadzenie u in _urzadzenia)
                {
                    string kosztTekst = u.KosztZakupu.ToString("F2", CultureInfo.InvariantCulture);
                    string wiersz = $"{u.Id}{SeparatorCsv}{u.Nazwa}{SeparatorCsv}{u.AdresIp}{SeparatorCsv}{u.Kategoria}{SeparatorCsv}{u.ProgSlaMs}{SeparatorCsv}{kosztTekst}";
                    zapis.WriteLine(wiersz);
                }
            }
        }
        catch (Exception ex)
        {
            PomocnikKonsoli.WypiszKolorowo($"Blad zapisu pliku danych: {ex.Message}", ConsoleColor.Red);
        }
    }
```
- **Co robi:** Zapisuje aktualny stan listy `_urzadzenia` do pliku CSV `devices.txt`.
- **Jak działa:**
  - Linia 227: `using (StreamWriter zapis = new StreamWriter(_sciezkaPliku, false))` otwiera plik do zapisu. Drugi argument `false` (*append = false*) oznacza **nadpisanie całego pliku od nowa** aktualną zawartością listy (dzięki czemu usunięte lub zaktualizowane rekordy odzwierciedlają bieżący stan bazy).
  - Linia 231: formatuje kwotę `KosztZakupu` do 2 miejsc po przecinku z kropką dziesiętną (`CultureInfo.InvariantCulture`), np. `"6500.00"`.
  - Linie 232–233: skleja 6 pól rozdzielonych średnikami `SeparatorCsv` i zapisuje gotowy wiersz metodą `zapis.WriteLine(wiersz)`.
  - Linie 237–240: łapie ewentualne wyjątki zapisu (np. plik tylko do odczytu) w bloku `catch`.
- **Odwołania:** Wywoływana automatycznie w `Dodaj()` (linia 58), `UsunPoId()` (linia 81), po edycji (`MenuGlowne.cs`, linia 169) oraz przy wyjściu z programu (`MenuGlowne.cs`, linia 66).

### Linia 242
*(Pusta linia)* – odstęp wizualny.

### Linia 243
```csharp
    // Odlozenie zdarzenia na stos najnowszych incydentow i dopisanie do pliku awarie.log
```
- **Co robi:** Komentarz opisujący obsługę awarii i powrotów do pracy.

### Linie 244–258
```csharp
    public void ZarejestrujIncydent(Incydent incydent)
    {
        _stosIncydentow.Push(incydent);
        try
        {
            using (StreamWriter log = new StreamWriter(_sciezkaLogow, true))
            {
                log.WriteLine(incydent.FormatujWpisLogu());
            }
        }
        catch (Exception ex)
        {
            PomocnikKonsoli.WypiszKolorowo($"Blad zapisu do awarie.log: {ex.Message}", ConsoleColor.Red);
        }
    }
```
- **Co robi:** Odkłada nowy obiekt `Incydent` na wierzchołek stosu w pamięci oraz dopisuje go na końcu pliku `awarie.log`.
- **Jak działa:**
  - Linia 246: `_stosIncydentow.Push(incydent)` kładzie zdarzenie na samym szczycie stosu LIFO.
  - Linia 249: `new StreamWriter(_sciezkaLogow, true)` otwiera plik `awarie.log` z drugim parametrem `true` (*append = true*), co oznacza **dopisywanie nowej linii na końcu pliku** bez kasowania wcześniejszej historii awarii! Jeśli plik jeszcze nie istnieje, zostaje automatycznie utworzony.
  - Linia 251: wywołuje `incydent.FormatujWpisLogu()` (z `Modele.cs`, linia 154) i zapisuje sformatowany wiersz ze znacznikiem czasu do pliku.
- **Odwołania:** Wywoływana przez `MonitorSieci.SprawdzIZapiszZmianeStanu()` (`MonitorSieci.cs`, linie 92 i 102).

### Linia 259
```csharp
}
```
- **Co robi:** Zamyka klasę `BazaUrzadzen` i kończy plik `BazaUrzadzen.cs`.
