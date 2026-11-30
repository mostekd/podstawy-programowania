# NMS_Monitor – System Ewidencji i Monitorowania Sieci oraz CCTV
Autor: Dawid Mostowski, nr albumu: 23659 · Podstawy programowania, rok akad. 2026/2027

---

## 1. Opis
`NMS_Monitor` (Network Management System) to konsolowa aplikacja napisana w języku **C# 15 (.NET 11)** przeznaczona dla administratorów małych i średnich sieci komputerowych, techników IT oraz instalatorów systemów monitoringu wizyjnego CCTV. Program rozwiązuje problem rozproszonej ewidencji sprzętu i braku szybkiej informacji o awariach routerów, punktów dostępowych Wi-Fi, serwerów, kamer IP oraz rejestratorów NVR. Aplikacja łączy trwałą bazę inwentarzową i kosztową urządzeń (CRUD w pliku CSV `devices.txt`) z aktywnym badaniem dostępności sieciowej protokołem ICMP Ping, kontrolą progów opóźnień SLA, trybem monitoringu na żywo (`Live Dashboard`) oraz automatycznym rejestrowaniem awarii i powrotów do pracy w pliku `awarie.log` i na stosie incydentów.

---

## 2. Uruchomienie i obsługa

### Wymagania techniczne
- Zainstalowane środowisko **.NET 11 SDK** (`net11.0`, język **C# 15**).
- System operacyjny Windows / Linux / macOS (Visual Studio 2022/2026 lub Visual Studio Code).
- Brak zewnętrznych bibliotek NuGet – wykorzystano wyłącznie standardowe biblioteki platformy .NET.

### Sposób uruchomienia
1. **Z poziomu terminala (z głównego katalogu rozwiązania):**
   ```powershell
   dotnet build NMS_Monitor.sln
   dotnet run --project NMS_Monitor
   ```
2. **Z poziomu Visual Studio:**
   Otwórz plik `NMS_Monitor.sln` i uruchom projekt klawiszem `F5` (lub `Ctrl + F5`).

### Opis menu głównego
Program działa w pętli głównej i udostępnia 9 funkcji merytorycznych oraz opcję bezpiecznego zakończenia:
- **`1`** – **Wyświetl tabelę urządzeń (oraz sortowanie wg kosztu)** – prezentuje wszystkie urządzenia w sformatowanej tabeli z kolorowym statusem i pozwala posortować sprzęt rosnąco lub malejąco wg kosztu zakupu własnym algorytmem bąbelkowym.
- **`2`** – **Dodaj nowe urządzenie** – wczytuje z pełną walidacją nazwę, adres IPv4, kategorię (`Siec`, `Serwer`, `CCTV`), próg SLA (ms) oraz koszt zakupu (PLN) i zapisuje rekord do pliku `devices.txt`.
- **`3`** – **Edytuj istniejące urządzenie** – umożliwia zmianę parametrów wybranego po ID urządzenia i aktualizuje plik `devices.txt`.
- **`4`** – **Usuń urządzenie** – usuwa wybrane urządzenie po potwierdzeniu (`T/N`) i zapisuje zmiany w pliku.
- **`5`** – **Wyszukaj urządzenia** – filtruje bazę po fragmencie nazwy, adresu IPv4 lub nazwie kategorii (bez rozróżniania wielkości liter).
- **`6`** – **Pinguj wybrane urządzenie** – wysyła pojedynczy pakiet ICMP Ping lub serię pakietów (2–10 prób) z wyliczeniem średniego czasu odpowiedzi.
- **`7`** – **Pinguj wszystkie urządzenia** – wykonuje zbiorczy test całej sieci i podsumowuje liczbę urządzeń `ONLINE`, `WYS. PING` oraz `OFFLINE`.
- **`8`** – **Live Dashboard (monitoring na żywo)** – cyklicznie co 3 sekundy odpytuje wszystkie urządzenia, odświeża kolorową tabelę i wyświetla najnowsze alerty ze stosu incydentów aż do naciśnięcia klawisza `Q` lub `Esc`.
- **`9`** – **Raport kosztów sprzętu i historia awarii** – oblicza łączną wartość, średnią, minimum i maksimum kosztów, prezentuje podział wydatków na kategorie ze słownika `Dictionary` oraz wypisuje do 10 najnowszych zdarzeń ze stosu `Stack<Incydent>`.
- **`0`** – **Zapisz dane i zakończ program** – zapisuje bazę do `devices.txt` i kończy działanie aplikacji.

### Przykładowy scenariusz użycia
1. Uruchom program – automatycznie wczyta 16 przykładowych urządzeń z pliku `NMS_Monitor/devices.txt`.
2. Wybierz opcję `1`, a następnie wpisz `M`, aby zobaczyć sprzęt posortowany od najdroższego do najtańszego.
3. Wybierz opcję `7`, aby zbadać całą sieć pakietami Ping – serwery lokalne (`127.0.0.1`) uzyskają status `ONLINE`, urządzenie z rygorystycznym SLA (`1.1.1.1`, SLA 2 ms) pokaże `WYS. PING`, a nieosiągalne adresy testowe (`192.0.2.x`) otrzymają status `OFFLINE` i trafią do `awarie.log`.
4. Wybierz opcję `9`, aby przejrzeć statystyki finansowe infrastruktury oraz stos ostatnich incydentów.
5. Wybierz opcję `8`, aby włączyć odświeżany na żywo `Live Dashboard` (zakończ klawiszem `Q`).

---

## 3. Struktura programu

Projekt składa się z **6 plików `.cs`** z podziałem odpowiedzialności na model danych, warstwę dostępu do plików i algorytmów, logikę sieciową oraz interfejs użytkownika:

| Plik | Klasa / Typ | Odpowiedzialność i najważniejsze składowe |
|---|---|---|
| `Program.cs` | `Program` | Punkt wejścia `Main` (ustawienie kodowania UTF-8, ustalenie ścieżek plików, inicjalizacja obiektów i start menu). |
| `Modele.cs` | `KategoriaUrzadzenia` (`enum`)<br>`StatusUrzadzenia` (`enum`)<br>`ElementSieci` (`abstract`)<br>`Urzadzenie` : `ElementSieci`<br>`Incydent` | Typy wyliczeniowe kategorii i statusów. Abstrakcyjna klasa bazowa `ElementSieci` (prywatne pola `_id`, `_nazwa`, `_adresIp`, metoda wirtualna `PobierzOpis()`). Klasa pochodna `Urzadzenie` (pola `_kategoria`, `_progSlaMs`, `_kosztZakupu`, `_ostatniStatus`, `_ostatniPingMs`, nadpisana metoda `PobierzOpis()`, wyrażenie `switch` w `PobierzTekstStatusu()`). Klasa `Incydent` (`DateTime DataZdarzenia`, `FormatujWpisLogu()`). |
| `BazaUrzadzen.cs` | `BazaUrzadzen` | Repozytorium przechowujące `List<Urzadzenie>` oraz `Stack<Incydent>`. Operacje CRUD (`Dodaj`, `TryZnajdzPoId`, `UsunPoId`, `Wyszukaj`), trwały zapis i odczyt CSV (`WczytajZPliku`, `ZapiszDoPliku`), dopisywanie do `awarie.log` (`ZarejestrujIncydent`), własne sortowanie bąbelkowe (`SortujWgKosztu`) i statystyki (`ObliczStatystykiKosztow`, `ObliczKosztyWgKategorii`). |
| `MonitorSieci.cs` | `MonitorSieci` | Wysyłanie pakietów ICMP `Ping` – dwie przeciążone metody `PingujUrzadzenie` (pojedynczy pakiet oraz seria pakietów), porównywanie opóźnienia z progiem SLA i wykrywanie przejścia w stan awarii lub powrotu do pracy (`SprawdzIZapiszZmianeStanu`). |
| `PomocnikKonsoli.cs` | `PomocnikKonsoli` (`static`) | Wielokrotnego użytku metody wczytujące i walidujące dane od użytkownika (`WczytajTekst`, `WczytajLiczbeCalkowita`, `WczytajKwote`, `WczytajAdresIp`, `WalidujAdresIp`, `WczytajKategorie`) oraz formatowanie kolorów i skracanie napisów. |
| `MenuGlowne.cs` | `MenuGlowne` | Obsługa pętli głównej menu, rysowanie wyrównanych tabel ASCII z kolorowymi statusami (`RysujTabele`), realizacja opcji 1–9 oraz pętli `UruchomLiveDashboard`. |

### Diagram relacji między klasami
```text
+-----------------------+
|  ElementSieci (abstr.)|
| - _id, _nazwa, _ip    |
| + PobierzOpis() virt. |
+-----------+-----------+
            ^
            | dziedziczenie
+-----------+-----------+          kompozycja           +--------------------+
|      Urzadzenie       | <---------------------------  |    BazaUrzadzen    |
| - _kategoria, _sla    |   List<Urzadzenie>            | - _urzadzenia      |
| - _kosztZakupu        |                               | - _stosIncydentow  |
| + PobierzOpis() overr.|   Stack<Incydent>             +---------+----------+
+-----------------------+   +--------------------+                ^
                            |      Incydent      | <--------------+
                            | - _dataZdarzenia   |                | używa
                            +--------------------+      +---------+----------+
                                                        |    MonitorSieci    |
                                                        +---------+----------+
                                                                  ^
                                                                  | używa
                                                        +---------+----------+
                                                        |     MenuGlowne     |
                                                        |  (PomocnikKonsoli) |
                                                        +--------------------+
```

---

## 4. Dane

Program wykorzystuje dwa pliki tekstowe zlokalizowane w katalogu projektu `NMS_Monitor/`:

1. **`NMS_Monitor/devices.txt`** – główna baza urządzeń w formacie CSV:
   - **Separator kolumn:** średnik `;`
   - **Format liczb zmiennoprzecinkowych:** `CultureInfo.InvariantCulture` (kropka dziesiętna niezależnie od ustawień regionalnych systemu Windows)
   - **Kolumny (6 pól):** `Id;Nazwa;AdresIp;Kategoria;ProgSlaMs;KosztZakupu`
   - **Przykładowe linie:**
     ```text
     1;Serwer-Lokalny-NMS;127.0.0.1;Serwer;10;6500.00
     2;Router-Brzegowy-MikroTik;192.168.1.1;Siec;15;1299.00
     12;Rejestrator-NVR-Glowny;127.0.0.1;CCTV;20;2890.00
     ```
   - Do projektu dołączono gotowy plik `devices.txt` zawierający **16 rekordów** reprezentujących routery, przełączniki, punkty Wi-Fi, serwery oraz kamery IP i rejestrator NVR.

2. **`NMS_Monitor/awarie.log`** – dziennik zdarzeń awarii i powrotów do pracy (dopisywany automatycznie w trybie *append*):
   - **Przykładowa linia:**
     ```text
     [2026-11-30 09:07:37] AWARIA (OFFLINE) | Kamera-IP-Brama-Wjazd (192.0.2.25) - Urzadzenie przestalo odpowiadac na pakiety ICMP Ping
     ```

---

## 5. Algorytmy

W klasie `BazaUrzadzen` zaimplementowano samodzielnie (bez użycia gotowych metod bibliotecznych takich jak `List.Sort()` czy `LINQ`) dwa algorytmy:

### 1. Sortowanie bąbelkowe (`BazaUrzadzen.SortujWgKosztu`)
- **Idea działania:** Algorytm tworzy kopię listy urządzeń, a następnie w dwóch zagnieżdżonych pętlach `for` porównuje koszty zakupu sąsiadujących ze sobą elementów (`kopia[j]` oraz `kopia[j + 1]`). Jeżeli elementy są w złej kolejności (w zależności od parametru `rosnaco`), zamienia je miejscami przy użyciu zmiennej pomocniczej `temp`. Zastosowano dodatkową flagę logiczną `czyZamieniono` – jeżeli w pełnym przebiegu pętli wewnętrznej nie wykonano żadnej zamiany, pętla zewnętrzna zostaje wcześniej przerwana (`break`), ponieważ lista jest już uporządkowana.
- **Złożoność czasowa:**
  - Pesymistyczna i średnia: $O(n^2)$ (gdy lista jest posortowana odwrotnie lub losowo – wymaga około $\frac{n(n-1)}{2}$ porównań).
  - Optymistyczna: $O(n)$ (gdy lista jest już posortowana – dzięki fladze `czyZamieniono` wykonuje tylko jedno przejście pętli).
- **Złożoność pamięciowa:** $O(n)$ na utworzenie bezpiecznej kopii listy wynikowej oraz $O(1)$ pamięci pomocniczej samego sortowania w miejscu na kopii.
- **Uzasadnienie wyboru:** W ewidencji sieciowej małej i średniej firmy baza liczy zazwyczaj od kilkunastu do kilkuset urządzeń, dla których czas wykonania $O(n^2)$ wynosi poniżej 1 milisekundy, a kod algorytmu jest całkowicie przejrzysty i łatwy w weryfikacji.

### 2. Jednoprzebiegowe wyznaczanie statystyk kosztów (`BazaUrzadzen.ObliczStatystykiKosztow`)
- **Idea działania:** Pojedyncza pętla `foreach` przechodzi przez listę urządzeń, sumując pole `KosztZakupu` oraz aktualizując na bieżąco wartość minimalną (`min`) i maksymalną (`max`), a na końcu wylicza średnią arytmetyczną i zwraca wynik jako krotkę `(Suma, Srednia, Min, Max)`.
- **Złożoność czasowa:** $O(n)$, **pamięciowa:** $O(1)$.

---

## 6. Mapa wymagań

### Wymagania obowiązkowe (W1–W12)

| Wymaganie | Gdzie w kodzie (plik → klasa → metoda / składowa) | Uzasadnienie / komentarz |
|---|---|---|
| **W1** – kompilacja i uruchomienie | `NMS_Monitor.sln`, `NMS_Monitor/NMS_Monitor.csproj` | Projekt kompiluje się bez błędów i ostrzeżeń (`0 Warning(s), 0 Error(s)`) w .NET 11 bez zewnętrznych zależności. |
| **W2** – menu tekstowe w pętli głównej | `MenuGlowne.cs` → `MenuGlowne` → `Uruchom()`, `PokazMenu()`, `WykonajOpcje()` | Pętla `while (czyDziala)` udostępnia 9 funkcji merytorycznych (opcje `1`–`9`) oraz wyjście z zapisem (`0`). |
| **W3** – dobrane typy danych, `const`, `enum` | `Modele.cs` → `KategoriaUrzadzenia`, `StatusUrzadzenia`, `Urzadzenie.KosztZakupu` (`decimal`), `Incydent.DataZdarzenia` (`DateTime`), stałe `const` w `Urzadzenie` i `BazaUrzadzen` | `decimal` zapobiega błędom zaokrągleń kwot PLN, `DateTime` rejestruje dokładny czas awarii, a `enum` porządkuje zamknięty zbiór kategorii i statusów. |
| **W4** – instrukcje warunkowe i pętle różnych rodzajów | `for`: `BazaUrzadzen.SortujWgKosztu()`, `MonitorSieci.PingujUrzadzenie()`<br>`foreach`: `MenuGlowne.RysujTabele()`<br>`while`: `MenuGlowne.Uruchom()`<br>`do...while`: `PomocnikKonsoli.WczytajLiczbeCalkowita()`<br>`switch` i wyrażenie `switch`: `MenuGlowne.WykonajOpcje()`, `Urzadzenie.PobierzTekstStatusu()` | Każdy rodzaj pętli i instrukcji warunkowej dobrano naturalnie do zadania (np. `do...while` wymusza co najmniej jednokrotne zapytanie użytkownika o dane). |
| **W5** – kolekcje (`List<T>` + inne struktury) | `BazaUrzadzen.cs` → `_urzadzenia` (`List<Urzadzenie>`), `_stosIncydentow` (`Stack<Incydent>`), `ObliczKosztyWgKategorii()` (`Dictionary<KategoriaUrzadzenia, decimal>`) | `List` przechowuje dynamiczną bazę urządzeń, `Stack` (LIFO) pozwala od razu pobierać najnowsze awarie z wierzchołka stosu, a `Dictionary` grupuje koszty wg kategorii. |
| **W6** – własny algorytm ze złożonością | `BazaUrzadzen.cs` → `BazaUrzadzen` → `SortujWgKosztu()` oraz `ObliczStatystykiKosztow()` | Samodzielna implementacja sortowania bąbelkowego $O(n^2)$ z flagą wcześniejszego stopu oraz algorytmu statystyk $O(n)$ bez metod bibliotecznych. |
| **W7** – krótkie metody, `Main` ≤ 20 linii, zaawansowane parametry | `Program.Main()` (17 linii); `out`: `BazaUrzadzen.TryZnajdzPoId()`; `ref`: `MenuGlowne.WykonajOpcje()`; parametr opcjonalny i przeciążanie: `MonitorSieci.PingujUrzadzenie()`; krotka: `BazaUrzadzen.ObliczStatystykiKosztow()` | Żadna metoda nie przekracza 37 linii; przeciążenie rozdziela pojedynczy i seryjny Ping, a `out` bezpiecznie zwraca znaleziony obiekt wraz z informacją `bool`. |
| **W8** – przetwarzanie tekstu i tabele | `PomocnikKonsoli.WalidujAdresIp()` (`Split`, `char.IsDigit`, `TryParse`), `BazaUrzadzen.ParsujLinieUrzadzenia()`, `MenuGlowne.RysujTabele()` | Parsowanie oktetów IPv4 i pól CSV bez wyrażeń regularnych oraz czytelne formatowanie kolumn tabeli z wyrównaniem szerokości. |
| **W9** – walidacja wejścia i `try...catch` | `PomocnikKonsoli.cs` (metody `Wczytaj...`), `BazaUrzadzen.WczytajZPliku()`, `BazaUrzadzen.ZapiszDoPliku()`, `MonitorSieci.PingujUrzadzenie()` | Błędne dane z klawiatury są odrzucane w pętlach `do...while`, uszkodzone linie CSV są pomijane, a wyjątki I/O i sieciowe są przechwytywane w `try...catch`. |
| **W10** – trwały zapis w pliku i `InvariantCulture` | `BazaUrzadzen.cs` → `WczytajZPliku()`, `ZapiszDoPliku()`, `ZarejestrujIncydent()` | Brak pliku przy pierwszym starcie nie powoduje błędu; strumienie zamyka blok `using`, a kwoty `decimal` są zapisywane w `CultureInfo.InvariantCulture`. |
| **W11** – dokumentacja `README.md` | `README.md` (oraz dodatkowo `DOKUMENTACJA_SZCZEGOLOWA.md` i `KARTA_PROJEKTU.md`) | Kompletna dokumentacja zawierająca opis, strukturę klas, format plików, złożoność algorytmów, mapę wymagań i tabelę testów. |
| **W12** – programowanie obiektowe i enkapsulacja | `Modele.cs` → `ElementSieci`, `Urzadzenie`, `Incydent`; klasy usługowe `BazaUrzadzen`, `MonitorSieci`, `MenuGlowne` | Wszystkie pola klas są prywatne (`private`), dostęp odbywa się przez właściwości `get`/`set` z walidacją, a `BazaUrzadzen.PobierzWszystkie()` zwraca kopię listy. |

### Elementy rozszerzone na ocenę wyższą (E1–E6)

| Element | Gdzie w kodzie (plik → klasa → metoda) | Uzasadnienie merytoryczne |
|---|---|---|
| **E1** – Dziedziczenie i polimorfizm | `Modele.cs` → `abstract class ElementSieci`, `class Urzadzenie : ElementSieci`, metoda `virtual` / `override PobierzOpis()`, użycie w `MenuGlowne.WyszukajWBazie()` | Wspólne cechy adresowalne wydzielono do klasy abstrakcyjnej, a wywołanie `element.PobierzOpis()` prezentuje polimorficzne zachowanie obiektów. |
| **E2** – Aktywna diagnostyka ICMP Ping | `MonitorSieci.cs` → `MonitorSieci.PingujUrzadzenie()` (pojedynczy i seryjny z `System.Net.NetworkInformation.Ping`) | Rzeczywiste badanie dostępności hostów IPv4 w sieci z pomiarem opóźnienia RTT w milisekundach i weryfikacją progu SLA. |
| **E3** – Tryb Live Dashboard w czasie rzeczywistym | `MenuGlowne.cs` → `UruchomLiveDashboard()`, `CzyNacisnietoWyjscie()` (`Console.KeyAvailable`) | Ciągły monitoring odświeżający tabelę na żywo co 3 sekundy z natychmiastową reakcją na klawisz wyjścia `Q` / `Esc` bez blokowania konsoli. |
| **E4** – Kolorowy interfejs statusów CLI | `MenuGlowne.cs` → `WypiszStatusKolorowo()`, `PomocnikKonsoli.WypiszKolorowo()` | Wizualne odróżnienie stanów pracy: zielony (`ONLINE`), żółty (`WYS. PING`) i czerwony (`OFFLINE`) ułatwia błyskawiczną ocenę stanu sieci. |
| **E5** – Automatyczny dziennik `awarie.log` i detekcja powrotu do pracy | `MonitorSieci.cs` → `SprawdzIZapiszZmianeStanu()`, `BazaUrzadzen.ZarejestrujIncydent()` | Logowanie zmian stanu zapobiega duplikowaniu wpisów przy trwającej awarii i automatycznie odnotowuje zarówno awarię, jak i wznowienie pracy urządzenia. |
| **E6** – Wielokryterialne wyszukiwanie i agregacja finansowa | `BazaUrzadzen.cs` → `Wyszukaj()`, `ObliczKosztyWgKategorii()` | Jednoczesne przeszukiwanie po nazwie, IP i kategorii oraz raportowanie wartości sprzętu w podziale na działy (`Siec`, `Serwer`, `CCTV`). |

---

## 7. Testy

Wszystkie poniższe przypadki testowe zostały przeprowadzone i zweryfikowane na skompilowanej aplikacji:

| Nr | Testowana funkcja / wymaganie | Dane wejściowe / warunki początkowe | Oczekiwany rezultat | Wynik |
|---|---|---|---|---|
| **T1** | Start z plikiem przykładowym (W10) | Plik `devices.txt` z 16 poprawnymi rekordami | Wczytanie wszystkich 16 urządzeń bez komunikatów o błędach | ZALICZONY |
| **T2** | Start bez pliku danych (W10) | Usunięty plik `devices.txt` przed uruchomieniem | Program uruchamia się poprawnie z pustą listą (`Liczba urzadzen: 0`), bez wyjątku | ZALICZONY |
| **T3** | Odporność na uszkodzony plik CSV (W9) | Dodane do `devices.txt` linie `USZKODZONA_LINIA` oraz `99;ZleIP;999.999.1.1;Siec;10;100` | Pominięcie błędnych linii, wyświetlenie żółtego ostrzeżenia i wczytanie poprawnych rekordów | ZALICZONY |
| **T4** | Walidacja nazwy i separatora CSV (W9) | Pusta nazwa `""` oraz nazwa ze średnikiem `"Router;1"` przy dodawaniu (opcja `2`) | Odrzucenie błędnych napisów z czytelnym komunikatem i ponowne pytanie w pętli `do...while` | ZALICZONY |
| **T5** | Walidacja adresu IPv4 (W8, W9) | Wpisanie `"999.10.10.1"`, `"192.168.abc.1"` oraz `"10.0.1"` | Komunikat o błędnym formacie/zakresie oktetów (0–255); akceptacja poprawnego `"127.0.0.1"` | ZALICZONY |
| **T6** | Walidacja kwoty `decimal` z przecinkiem i kropką (W3, W10) | Wpisanie `"abc"`, `"-10"`, a następnie `"499,90"` | Odrzucenie tekstu i kwoty ujemnej; zamiana `499,90` i zapis w pliku jako `499.90` (`InvariantCulture`) | ZALICZONY |
| **T7** | Sortowanie bąbelkowe wg kosztu (W6) | Wybór opcji `1`, następnie `M` (malejąco) oraz `R` (rosnąco) | Na pierwszym miejscu malejąco `Serwer-Bazy-SQL` (`11400.00 PLN`), na końcu `Kamera-IP-Parking` (`549.00 PLN`) | ZALICZONY |
| **T8** | Badanie Ping – status `ONLINE` (E2) | Opcja `6`, ID `1` (`127.0.0.1`, SLA `10 ms`), seria 3 pakietów | Odebrano `3/3` pakiety, czas `0 ms`, status w kolorze zielonym `ONLINE` | ZALICZONY |
| **T9** | Badanie Ping – przekroczenie SLA `WYS. PING` (E2) | Opcja `6`, ID `4` (`1.1.1.1`, rygorystyczne SLA `2 ms`) przy aktywnym internecie | Odpowiedź ok. `15 ms` > `2 ms`, status w kolorze żółtym `WYS. PING` | ZALICZONY |
| **T10** | Badanie Ping – awaria `OFFLINE` i zapis logu (W5, E5) | Opcja `6`, ID `13` (`192.0.2.25` – adres nieosiągalny) | Status `OFFLINE`, dopisanie wiersza `AWARIA (OFFLINE)` do `awarie.log` i odłożenie na `Stack<Incydent>` | ZALICZONY |
| **T11** | Wykrycie powrotu urządzenia po awarii (E5) | Zmiana IP urządzenia po awarii na `127.0.0.1` (opcja `3`) i ponowny Ping (opcja `6`) | Zmiana statusu na `ONLINE`, dopisanie wpisu `POWROT DO PRACY` do `awarie.log` i na szczyt stosu | ZALICZONY |
| **T12** | Raport statystyk i usuwanie rekordu (W5, W7) | Opcja `9` dla 16 rekordów oraz usunięcie testowego ID `17` w opcji `4` | Suma `47126.98 PLN`, średnia `2945.44 PLN`, poprawne sumy w `Dictionary` i trwałe usunięcie rekordu z pliku | ZALICZONY |

---

## 8. Źródła i oświadczenie

### Wykorzystane źródła
1. Dokumentacja oficjalna **Microsoft Learn (.NET / C#)**:
   - Klasa `System.Net.NetworkInformation.Ping` – wysyłanie żądań echa ICMP i obsługa obiektu `PingReply`.
   - Klasy `System.IO.StreamReader` oraz `System.IO.StreamWriter` – odczyt i zapis plików tekstowych z instrukcją `using`.
   - Struktura `System.Globalization.CultureInfo.InvariantCulture` – niezależne od regionu formatowanie i parsowanie typu `decimal`.
   - Kolekcje generyczne `List<T>`, `Stack<T>` oraz `Dictionary<TKey, TValue>`.
2. Materiały z ćwiczeń laboratoryjnych 1–4 z przedmiotu *Podstawy programowania*.
3. Wsparcie narzędzia AI (asystent programistyczny) – pomoc w uporządkowaniu struktury klas i metod zgodnie z wymaganiami technicznymi instrukcji, konsultacja obsługi wyjątków sieciowych w klasie `Ping` oraz przygotowanie szablonu dokumentacji i przypadków testowych.

### Oświadczenie o samodzielności
Oświadczam, że niniejszy projekt został przygotowany przeze mnie ze zrozumieniem całości oddanego kodu źródłowego, zastosowanych struktur danych oraz algorytmów, i jestem gotowy/a do jego samodzielnego wyjaśnienia oraz modyfikacji podczas obrony projektu.
