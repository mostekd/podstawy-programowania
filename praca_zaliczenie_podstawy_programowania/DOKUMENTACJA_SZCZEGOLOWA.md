# Dokumentacja szczegółowa programu NMS_Monitor (.NET 11 / C# 15)
**Przewodnik krok po kroku po całym kodzie, przygotowanie do prezentacji, ściąga na obronę i instrukcja modyfikacji na żywo**

---

## Spis treści
1. [Jak działa program od A do Z (przepływ działania)](#1-jak-działa-program-od-a-do-z-przepływ-działania)
2. [Omówienie każdego pliku i każdej metody krok po kroku](#2-omówienie-każdego-pliku-i-każdej-metody-krok-po-kroku)
3. [Wyjaśnienie konstrukcji C# użytych w projekcie (prostym językiem)](#3-wyjaśnienie-konstrukcji-c-użytych-w-projekcie-prostym-językiem)
4. [Śledzenie algorytmu sortowania bąbelkowego na 3 elementach](#4-śledzenie-algorytmu-sortowania-bąbelkowego-na-3-elementach)
5. [Ściąga na obronę – odpowiedzi na pytania prowadzącego (pkt 9.2 PDF)](#5-ściąga-na-obronę--odpowiedzi-na-pytania-prowadzącego-pkt-92-pdf)
6. [Gotowe przepisy na „Modyfikację kodu na żywo” w 2 minuty (pkt 9.3 PDF)](#6-gotowe-przepisy-na-modyfikację-kodu-na-żywo-w-2-minuty-pkt-93-pdf)
7. [Scenariusz 3–4 minutowej prezentacji oraz instrukcja oddania ZIP](#7-scenariusz-34-minutowej-prezentacji-oraz-instrukcja-oddania-zip)

---

## 1. Jak działa program od A do Z (przepływ działania)

Wyobraź sobie program jako czterech współpracowników, z których każdy ma jedno jasne zadanie:
1. **`Program.cs` (Kierownik startowy)** – uruchamia się jako pierwszy, ustawia polskie znaki (UTF-8), sprawdza gdzie leżą pliki `devices.txt` i `awarie.log`, tworzy pozostałe obiekty i przekazuje sterowanie do menu.
2. **`Modele.cs` (Szablony kartotek)** – definiuje, jak wygląda pojedyncze `Urzadzenie` (ma ID, nazwę, IP, kategorię, próg SLA i koszt zakupu) oraz jak wygląda pojedynczy `Incydent` (data awarii, nazwa urządzenia i opis).
3. **`BazaUrzadzen.cs` (Magazynier / Księgowy)** – trzyma listę wszystkich urządzeń w pamięci (`List<Urzadzenie>`) oraz stos ostatnich awarii (`Stack<Incydent>`). Potrafi wczytać dane z pliku `devices.txt`, zapisać je z powrotem, dopisać linijkę do `awarie.log`, posortować sprzęt po cenie i policzyć statystyki finansowe.
4. **`MonitorSieci.cs` (Technik sieciowy)** – wysyła prawdziwe pakiety `Ping` pod adres IP urządzenia, mierzy czas odpowiedzi w milisekundach i decyduje:
   - jeśli urządzenie odpowiedziało i czas `<= ProgSlaMs` → status **`ONLINE`** (zielony),
   - jeśli urządzenie odpowiedziało, ale czas `> ProgSlaMs` → status **`WYS. PING`** (żółty),
   - jeśli urządzenie nie odpowiedziało w ciągu `900 ms` → status **`OFFLINE`** (czerwony).
   Dodatkowo porównuje **nowy status z poprzednim statusem**: jeśli urządzenie właśnie padło (wcześniej nie było `OFFLINE`, a teraz jest `OFFLINE`) albo właśnie wstało po awarii (wcześniej było `OFFLINE`, a teraz odpowiada), każe `BazaUrzadzen` zapisać zdarzenie do `awarie.log` i położyć je na stosie incydentów!
5. **`MenuGlowne.cs` + `PomocnikKonsoli.cs` (Recepcja / Ekran użytkownika)** – wyświetla na ekranie ponumerowane opcje `0–9`, rysuje równe tabelki z kolorami i pilnuje, żeby użytkownik nie wpisał błędnych danych (np. liter zamiast ceny albo adresu IP `999.999.999.999`).

### Co dzieje się sekunda po sekundzie po uruchomieniu programu?
1. Startuje metoda `Main` w `Program.cs`.
2. Tworzony jest obiekt `BazaUrzadzen`, który wywołuje `WczytajZPliku()`.
3. `WczytajZPliku()` otwiera `devices.txt`, czyta go linijka po linijce, dzieli każdą linijkę średnikiem `;` na 6 części i tworzy obiekty `Urzadzenie` dodawane do listy `_urzadzenia`.
4. Uruchamia się `menu.Uruchom()` – czyli pętla `while (czyDziala)`, która pokazuje menu, czeka na wpisanie numeru `0–9` i w instrukcji `switch` wywołuje odpowiednią metodę.
5. Każde dodanie (`2`), edycja (`3`) lub usunięcie (`4`) od razu zapisuje aktualną listę do `devices.txt`.
6. Gdy użytkownik wybierze `0`, program dla pewności jeszcze raz zapisuje plik `devices.txt`, zmienia zmienną `czyDziala = false`, pętla `while` się kończy i program zamyka się bezpiecznie.

---

## 2. Omówienie każdego pliku i każdej metody krok po kroku

### Plik 1: `NMS_Monitor/Program.cs`
To najkrótszy plik w projekcie (wymaganie W7 mówi, że `Main` nie może przekraczać ok. 20 linii – u nas ma 17 linii).
- **`Main(string[] args)`**:
  - `Console.OutputEncoding = Encoding.UTF8;` – włącza obsługę kodowania UTF-8 w konsoli.
  - Wywołuje `UstaliSciezkePliku("devices.txt")`, a na podstawie folderu bazy wyznacza ścieżkę dla `awarie.log`.
  - Tworzy obiekty `BazaUrzadzen`, wywołuje `baza.WczytajZPliku()`, tworzy `MonitorSieci` oraz `MenuGlowne` i uruchamia `menu.Uruchom()`.
- **`UstaliSciezkePliku(string nazwaPliku)`**:
  - Pomocnicza metoda, która sprawdza, czy `devices.txt` leży w bieżącym folderze, w podfolderze `NMS_Monitor/`, czy 3 poziomy wyżej od folderu `bin/Debug/net11.0` (gdy uruchamiasz program zieloną strzałką `F5` w Visual Studio). Dzięki temu program zawsze pracuje na tym samym pliku `devices.txt`!

---

### Plik 2: `NMS_Monitor/Modele.cs`
Zawiera definicje typów danych używanych w całym programie:
- **`enum KategoriaUrzadzenia`** (`Siec = 1`, `Serwer = 2`, `CCTV = 3`) – typ wyliczeniowy. Zamiast pisać kategorię z palca jako zwykły `string` (gdzie ktoś mógłby zrobić literówkę `"Seirwer"`), mamy zamkniętą listę 3 dozwolonych wartości.
- **`enum StatusUrzadzenia`** (`Nieznany = 0`, `Online = 1`, `WysokiPing = 2`, `Offline = 3`) – określa stan urządzenia. Nowo wczytane z pliku urządzenie przed pierwszym pingiem ma stan `Nieznany` (wyświetlany jako `BRAK DANYCH`).
- **`abstract class ElementSieci`** – klasa bazowa (abstrakcyjna, czyli nie można utworzyć samego `new ElementSieci(...)`, służy jako fundament dla konkretnych klas):
  - Ma prywatne pola `_id`, `_nazwa`, `_adresIp` oraz publiczne właściwości `Id`, `Nazwa`, `AdresIp`.
  - W sekcjach `set` właściwości sprawdzamy poprawność (np. `if (value > 0) _id = value;` oraz `value.Trim()`, które ucina przypadkowe spacje na początku i końcu nazwy).
  - Ma metodę wirtualną `public virtual string PobierzOpis()`, którą klasy dziedziczące mogą nadpisać po swojemu.
- **`class Urzadzenie : ElementSieci`** – główna klasa dziedzicząca po `ElementSieci`:
  - Stałe `const`: `MinProgSlaMs = 1`, `MaxProgSlaMs = 5000`, `MaxKosztZakupu = 1000000m` (zgodnie z W3 nie używamy „magicznych liczb” wpisanych luzem w kodzie).
  - Dodaje pola prywatne i właściwości: `Kategoria`, `ProgSlaMs`, `KosztZakupu` (`decimal`), `OstatniStatus` oraz `OstatniPingMs`.
  - Konstruktor przekazuje `id`, `nazwa`, `adresIp` do klasy bazowej przez `: base(id, nazwa, adresIp)`.
  - **`override PobierzOpis()`** – nadpisuje metodę z klasy bazowej, zwracając pełny opis ze wszystkimi parametrami i kosztem.
  - **`PobierzTekstStatusu()`** – używa nowoczesnego wyrażenia `switch` (`OstatniStatus switch { ... }`), aby zamienić wartość `enum` na napis do tabeli (`"ONLINE"`, `"WYS. PING"`, `"OFFLINE"`, `"BRAK DANYCH"`).
- **`class Incydent`** – drugi rodzaj obiektu w dziedzinie programu:
  - Przechowuje dokładną datę i godzinę zdarzenia (`DateTime DataZdarzenia`), nazwę urządzenia, adres IP, typ zdarzenia (`"AWARIA (OFFLINE)"` lub `"POWROT DO PRACY"`) oraz szczegóły.
  - **`FormatujWpisLogu()`** – skleja te informacje w czytelną linijkę logu ze znacznikiem czasu `[RRRR-MM-DD GG:MM:SS]`.

---

### Plik 3: `NMS_Monitor/BazaUrzadzen.cs`
Serce przechowywania i przetwarzania danych:
- **Pola klasy**:
  - `_urzadzenia` (`List<Urzadzenie>`) – dynamiczna lista wszystkich urządzeń.
  - `_stosIncydentow` (`Stack<Incydent>`) – stos najnowszych incydentów (działa jak stos talerzy: co położysz ostatnie metodą `Push`, to leży na samej górze!).
- **`PobierzWszystkie()`** – zwraca `new List<Urzadzenie>(_urzadzenia)`, czyli **kopię** listy, żeby kod z zewnątrz nie mógł przypadkiem wyczyścić prywatnej listy z pominięciem metod klasy.
- **`PobierzOstatnieIncydenty(int limit = 10)`** – przegląda stos `_stosIncydentow` pętlą `foreach` (od najnowszego do najstarszego) i zwraca maksymalnie `limit` ostatnich wpisów. Parametr `limit = 10` jest **parametrem opcjonalnym** – jeśli wywołasz `PobierzOstatnieIncydenty()` bez argumentu, przyjmie `10`, a w Dashboardzie wywołujemy `PobierzOstatnieIncydenty(5)`.
- **`WygenerujNoweId()`** – szuka największego `Id` na liście i zwraca `maxId + 1` (dzięki temu po usunięciu urządzenia ze środka listy nowe ID nigdy się nie zduplikuje!).
- **`Dodaj(Urzadzenie nowe)`** – dopisuje urządzenie do listy i od razu wywołuje `ZapiszDoPliku()`.
- **`TryZnajdzPoId(int id, out Urzadzenie znalezione)`** – przeszukuje listę pętlą `foreach`. Zwraca `true` (gdy znalazł) lub `false` (gdy nie ma takiego ID), a znaleziony obiekt przekazuje przez parametr wyjściowy `out`.
- **`UsunPoId(int id)`** – korzysta z `TryZnajdzPoId`, usuwa obiekt z listy i zapisuje plik.
- **`Wyszukaj(string fraza)`** – zamienia szukaną frazę oraz pola urządzenia na małe litery (`.ToLower()`) i sprawdza `.Contains(...)` jednocześnie w nazwie, adresie IP oraz nazwie kategorii.
- **`SortujWgKosztu(bool rosnaco = true)`** – nasz własny algorytm sortowania bąbelkowego (szczegółowo rozpisany w rozdziale 4 poniżej).
- **`ObliczStatystykiKosztow()`** – w jednej pętli `foreach` liczy sumę, minimum, maksimum oraz średnią kosztów i zwraca wszystkie 4 liczby naraz jako **krotkę** `(Suma, Srednia, Min, Max)`.
- **`ObliczKosztyWgKategorii()`** – tworzy słownik `Dictionary<KategoriaUrzadzenia, decimal>` z trzema kluczami (`Siec`, `Serwer`, `CCTV`) i sumuje wydatki w każdej grupie.
- **`WczytajZPliku()` oraz `ParsujLinieUrzadzenia(...)`**:
  - Jeśli plik nie istnieje (`!File.Exists(...)`), po prostu kończy działanie bez błędu (zgodnie z W10).
  - Otwiera plik w bloku `using (StreamReader czytnik = ...)` wewnątrz `try...catch`.
  - Dla każdej niepustej linii wywołuje `ParsujLinieUrzadzenia`, która rozbija tekst `linia.Split(';')` na 6 części i bezpiecznie parsuje je przez `TryParse`. Jeśli ktoś ręcznie zepsuł linijkę w notatniku, `ParsujLinieUrzadzenia` zwróci `false`, program zwiększy licznik `pominiete++`, wypisze ostrzeżenie na żółto i działa dalej bez awarii!
- **`ZapiszDoPliku()`** – zapisuje każde urządzenie do `devices.txt`, formatując cenę przez `CultureInfo.InvariantCulture` (zawsze z kropką, np. `6500.00`).
- **`ZarejestrujIncydent(Incydent incydent)`** – odkłada incydent na stos (`_stosIncydentow.Push(incydent)`) oraz dopisuje go na końcu pliku `awarie.log` (`new StreamWriter(_sciezkaLogow, true)` – drugi parametr `true` oznacza **dopisywanie na końcu pliku**, a nie nadpisywanie!).

---

### Plik 4: `NMS_Monitor/MonitorSieci.cs`
Odpowiada za komunikację sieciową ICMP Ping. Posiada **dwie przeciążone metody o tej samej nazwie `PingujUrzadzenie`** (kompilator rozróżnia je po liście parametrów):
1. **`PingujUrzadzenie(Urzadzenie urz, int timeoutMs = DomyslnyTimeoutMs)`**:
   - Zapamiętuje dotychczasowy stan w zmiennej `poprzedniStatus`.
   - W bloku `try...catch` tworzy obiekt `using (Ping ping = new Ping())` i wysyła pakiet `ping.Send(urz.AdresIp, timeoutMs)`.
   - Jeśli `odpowiedz.Status == IPStatus.Success`, zapisuje czas w ms (`RoundtripTime`) i sprawdza warunek SLA: gdy `OstatniPingMs > ProgSlaMs`, ustawia `WysokiPing`, w przeciwnym razie `Online`.
   - Jeśli odpowiedź nie przyszła lub wystąpił wyjątek sieciowy (np. odłączona karta sieciowa), wywołuje `UstawStanAwarii(urz)` (`OstatniPingMs = -1`, `Offline`).
   - Na koniec wywołuje `SprawdzIZapiszZmianeStanu(urz, poprzedniStatus)`.
2. **`PingujUrzadzenie(Urzadzenie urz, int liczbaPakietow, out int sredniPingMs)`**:
   - W pętli `for (int nr = 1; nr <= liczbaPakietow; nr++)` wysyła serię pakietów (z krótką przerwą `Thread.Sleep(250)` między pakietami, jak w systemowym poleceniu `ping`), zlicza odebrane pakiety i oblicza średni czas odpowiedzi w parametrze `out sredniPingMs`.
3. **`SprawdzIZapiszZmianeStanu(...)`**:
   - Wykrywa dwa kluczowe momenty:
     - **Nowa awaria**: teraz jest `Offline`, a przed chwilą nie było `Offline` → tworzy incydent `"AWARIA (OFFLINE)"`.
     - **Powrót do pracy**: przed chwilą było `Offline`, a teraz urządzenie odpowiedziało (`Online` lub `WysokiPing`) → tworzy incydent `"POWROT DO PRACY"`.

---

### Plik 5: `NMS_Monitor/PomocnikKonsoli.cs`
Klasa statyczna (`static class`), czyli zbiór gotowych narzędzi pomocniczych, do których nie trzeba tworzyć obiektu słowem `new`:
- **`WczytajTekst`**, **`WczytajLiczbeCalkowita`**, **`WczytajKwote`**, **`WczytajAdresIp`** – wszystkie używają pętli **`do...while (!poprawne)`**. Dopóki użytkownik wpisuje błędną wartość, program wyświetla czerwony komunikat z podpowiedzią i pyta ponownie. W `WczytajKwote` zamieniamy przecinek na kropkę (`.Replace(',', '.')`), dzięki czemu użytkownik może wpisać zarówno `199,99`, jak i `199.99`!
- **`WalidujAdresIp(string ip, out string komunikatBledu)`** – sprawdza adres IPv4 w 4 prostych krokach bez trudnych wyrażeń regularnych:
  1. Sprawdza, czy napis nie jest pusty.
  2. Dzieli napis po kropkach `ip.Split('.')` i sprawdza, czy wyszły dokładnie 4 oktety.
  3. Sprawdza pętlą `foreach (char znak in oktet)`, czy każdy znak jest cyfrą (`char.IsDigit(znak)`).
  4. Zamienia każdy oktet przez `int.TryParse` na liczbę i sprawdza zakres `0–255`.
- **`SkrocTekst(string tekst, int maxDlugosc)`** – jeśli ktoś nada urządzeniu bardzo długą nazwę, przycina ją z wielokropkiem `"..."`, żeby ramka tabeli w konsoli nigdy się nie rozjechała.

---

### Plik 6: `NMS_Monitor/MenuGlowne.cs`
Łączy wszystkie elementy w wygodny interfejs użytkownika:
- **`Uruchom()`**, **`PokazMenu()`**, **`WykonajOpcje(string wybor, ref bool czyDziala)`** – główna pętla programu i instrukcja `switch`. Zwróć uwagę na słowo kluczowe `ref bool czyDziala`: dzięki `ref`, gdy w opcji `"0"` ustawimy `czyDziala = false`, zmiana ta widoczna jest bezpośrednio w metodzie `Uruchom()`, co kończy pętlę `while`!
- **`RysujTabele(List<Urzadzenie> lista)`** – drukuje tabelę z wyrównaniem kolumn w interpolacji stringów, np. `{nazwa,-20}` (wyrównaj do lewej na 20 znakach) oraz `{u.KosztZakupu,10:F2}` (wyrównaj do prawej na 10 znakach z dwoma miejscami po przecinku).
- **`UruchomLiveDashboard()`** oraz **`CzyNacisnietoWyjscie(int czasOczekiwaniaMs)`** – w pętli `while (aktywny)` pinguje wszystkie urządzenia, czyści ekran, rysuje zaktualizowaną tabelę i 5 ostatnich awarii ze stosu, a następnie czeka 3000 ms (sprawdzając co 100 ms właściwość `Console.KeyAvailable`, dzięki czemu naciśnięcie `Q` lub `Esc` zamyka Dashboard natychmiast, bez czekania do końca 3 sekund!).

---

## 3. Wyjaśnienie konstrukcji C# użytych w projekcie (prostym językiem)

- **`decimal` vs `double`**: Typ `double` przechowuje ułamki w systemie dwójkowym (binarnym), przez co `0.1 + 0.2` może dać `0.30000000000000004`. Typ `decimal` przechowuje ułamki dziesiętnie, dlatego w C# **zawsze używamy `decimal` do pieniędzy i kwot**.
- **`List<T>` vs `Stack<T>` vs `Dictionary<K,V>`**:
  - `List<Urzadzenie>` to zwykła lista indeksowana `0, 1, 2...` – idealna do tabeli, dodawania i usuwania.
  - `Stack<Incydent>` to stos **LIFO** (*Last-In, First-Out* – ostatni weszło, pierwszy wyjdzie). Najnowsza awaria trafia metodą `Push` na sam wierzchołek, więc od razu mamy ją na pierwszym miejscu bez sortowania po dacie.
  - `Dictionary<KategoriaUrzadzenia, decimal>` to słownik **klucz → wartość** (jak spis treści). Dla każdej kategorii (`Siec`, `Serwer`, `CCTV`) przechowuje zsumowaną kwotę w PLN. Klucze w słowniku muszą być unikalne.
- **Enkapsulacja (`private` + właściwości `get`/`set`)**: Pola w klasach są oznaczone jako `private` (np. `_kosztZakupu`), żeby żadna inna klasa nie mogła wpisać tam np. `-5000`. Dostęp daje właściwość `KosztZakupu`, której sekcja `set` sprawdza warunek `if (value >= 0 && value <= MaxKosztZakupu)`.
- **Polimorfizm (`virtual` / `override`)**: Klasa `ElementSieci` definiuje metodę `virtual string PobierzOpis()`, a klasa `Urzadzenie` nadpisuje ją słowem `override`. Nawet jeśli trzymamy obiekt w zmiennej typu bazowego `ElementSieci element = urzadzenie;` (jak w `MenuGlowne.WyszukajWBazie()`), C# wywoła bogatszą wersję metody z klasy `Urzadzenie`.
- **`TryParse` vs `Parse`**: `int.Parse("abc")` wyrzuca wyjątek `FormatException` (awaria, jeśli nie ma `try...catch`). Natomiast `int.TryParse("abc", out int wynik)` **nigdy nie wyrzuca wyjątku** – po prostu zwraca `false`, co pozwala elegancko poprosić użytkownika o ponowne wpisanie liczby.
- **Instrukcja `using (StreamWriter ...)`**: Gwarantuje automatyczne wywołanie metody `Dispose()` (czyli opróżnienie bufora i zamknięcie pliku na dysku) nawet wtedy, gdy wewnątrz bloku wystąpi wyjątek!
- **`CultureInfo.InvariantCulture`**: Na polskim Windowsie separatorem ułamków jest przecinek (`6500,00`), a na amerykańskim kropka (`6500.00`). Gdyby zapisać plik w polskiej kulturze i otworzyć go na komputerze z angielskim systemem, odczyt mógłby się nie udać. `InvariantCulture` wymusza zawsze uniwersalną kropkę (`6500.00`).

---

## 4. Śledzenie algorytmu sortowania bąbelkowego na 3 elementach

Na obronie prowadzący bardzo często prosi (pkt 9.2 PDF):
> *„Przeprowadź działanie swojego algorytmu na trzech elementach. Jaka jest jego złożoność i co by się stało dla 1 000 000 rekordów?”*

Oto gotowa odpowiedź krok po kroku dla `SortujWgKosztu(rosnaco: true)` na 3 urządzeniach o kosztach: **`[3000, 1000, 2000]`** (`n = 3`):

1. **Przebieg zewnętrzny `i = 0`** (`j` idzie od `0` do `n - 1 - 0 = 2`, czyli `j = 0` oraz `j = 1`):
   - `j = 0`: porównujemy `kopia[0]` (`3000`) i `kopia[1]` (`1000`). Ponieważ `3000 > 1000`, zamieniamy je miejscami (`czyZamieniono = true`). Lista ma postać: **`[1000, 3000, 2000]`**.
   - `j = 1`: porównujemy `kopia[1]` (`3000`) i `kopia[2]` (`2000`). Ponieważ `3000 > 2000`, zamieniamy je miejscami (`czyZamieniono = true`). Lista ma postać: **`[1000, 2000, 3000]`** (największy element „wypłynął jak bąbelek” na sam koniec!).
2. **Przebieg zewnętrzny `i = 1`** (`j` idzie od `0` do `n - 1 - 1 = 1`, czyli tylko `j = 0`):
   - `j = 0`: porównujemy `kopia[0]` (`1000`) i `kopia[1]` (`2000`). Warunek `1000 > 2000` jest fałszywy – brak zamiany (`czyZamieniono` zostaje `false`).
   - Na końcu przebiegu `if (!czyZamieniono) break;` przerywa pętlę.
3. **Wynik końcowy:** **`[1000, 2000, 3000]`**.
- **Co by się stało dla 1 000 000 rekordów?** Ponieważ złożoność to $O(n^2)$, liczba porównań rzędu $\frac{10^6 \cdot 10^6}{2} = 5 \cdot 10^{11}$ (500 miliardów operacji) zajęłaby kilka–kilkanaście minut. Dla miliona rekordów należałoby użyć algorytmu o złożoności $O(n \log n)$, np. QuickSort lub MergeSort (`List.Sort()`), który wykonałby tylko ok. 20 milionów operacji (ułamek sekundy). Dla naszej bazy kilkudziesięciu urządzeń sieciowych $O(n^2)$ trwa ułamek milisekundy.

---

## 5. Ściąga na obronę – odpowiedzi na pytania prowadzącego (pkt 9.2 PDF)

| Pytanie prowadzącego z instrukcji (pkt 9.2) | Twoja odpowiedź na obronie (wprost do naszego kodu) |
|---|---|
| **Dlaczego pole `KosztZakupu` ma typ `decimal`, a nie `double`?** | Ponieważ `KosztZakupu` reprezentuje kwotę pieniężną w PLN. `decimal` używa reprezentacji dziesiętnej i nie powoduje błędów zaokrągleń binarnych jak `double`. |
| **Co się stanie, gdy w pętli sortowania w `SortujWgKosztu` zmienimy `j < n - 1 - i` na `j <= n - 1 - i`?** | Dla `i = 0` i ostatniego kroku `j = n - 1` wyrażenie `kopia[j + 1]` odwoła się do indeksu `kopia[n]`, co rzuci wyjątek `ArgumentOutOfRangeException` (wyjście poza zakres listy). |
| **Dlaczego w metodach wczytujących w `PomocnikKonsoli` zastosowano `do...while`, a nie `while`?** | Ponieważ zawsze musimy zapytać użytkownika o wpisanie danych **przynajmniej jeden raz**, a dopiero potem sprawdzić warunek poprawności i ewentualnie powtórzyć pytanie. |
| **Dlaczego do kosztów wg kategorii wybrano `Dictionary`, a do incydentów `Stack` zamiast `List`?** | `Dictionary` wiąże unikalny klucz kategorii (`Siec`, `Serwer`, `CCTV`) bezpośrednio z sumą kosztów w czasie $O(1)$. `Stack` realizuje zasadę LIFO, więc najnowsze awarie są od razu na wierzchołku stosu. Próba wywołania `.Add()` istniejącego klucza w `Dictionary` rzuciłaby `ArgumentException` (dlatego u nas inicjalizujemy 3 klucze, a potem modyfikujemy wartość przez indeksator `zestawienie[u.Kategoria] += ...`). |
| **Czy metoda `BazaUrzadzen.PobierzWszystkie()` zwraca kopię listy, czy referencję do niej?** | Zwraca **nową kopię listy** (`new List<Urzadzenie>(_urzadzenia)`). Dzięki temu zewnętrzne klasy (np. menu przy sortowaniu) nie mogą zepsuć wewnętrznej kolekcji `_urzadzenia` bez użycia metod repozytorium. |
| **Czym różni się parametr `out` w `TryZnajdzPoId` od zwykłego parametru i od `ref`?** | Zwykły parametr przekazuje wartość tylko do wnętrza metody. Parametr `out` pozwala metodzie zwrócić dodatkową wartość na zewnątrz (i metoda **musi** przypisać mu wartość przed wyjściem). W odróżnieniu od `ref` (użytego przy `ref bool czyDziala`), zmienna przekazywana jako `out` nie musi być wcześniej zainicjalizowana. |
| **Dlaczego klasa `PomocnikKonsoli` i jej metody są `static`?** | Ponieważ nie przechowują żadnego stanu (pól obiektu) – są uniwersalnymi funkcjami narzędziowymi do wczytywania danych i kolorowania tekstu, wywoływanymi bezpośrednio przez nazwę klasy. |
| **Którą wersję przeciążonej metody `PingujUrzadzenie` wywoła kompilator?** | Rozpoznaje to na etapie kompilacji po liczbie i typach argumentów: `PingujUrzadzenie(urz)` wywoła wersję 1-pakietową (z domyślnym `timeoutMs = 900`), a `PingujUrzadzenie(urz, ile, out int sredni)` wywoła wersję seryjną. |
| **Pokaż, co się stanie, gdy plik `devices.txt` zostanie uszkodzony.** | Metoda `ParsujLinieUrzadzenia` zwróci `false` dla błędnej linii (bo używa `Split` i `TryParse`), `WczytajZPliku` pominie uszkodzony wiersz, wypisze żółte ostrzeżenie o liczbie pominiętych linii i bezpiecznie wczyta pozostałe poprawne urządzenia. |
| **Dlaczego pola w `ElementSieci` i `Urzadzenie` są prywatne? Co sprawdza `set`?** | To hermetyzacja (enkapsulacja) – ukrywamy pola `_id`, `_nazwa`, `_progSlaMs`, `_kosztZakupu` przed niekontrolowaną zmianą. Sekcja `set` pilnuje np. aby `ProgSlaMs` mieścił się w `1–5000`, `KosztZakupu >= 0`, a napisy nie były puste i miały usunięte spacje (`.Trim()`). |
| **Która wersja `PobierzOpis()` zostanie wywołana dla zmiennej `ElementSieci element` w `WyszukajWBazie()`?** | Zostanie wywołana nadpisana wersja `override PobierzOpis()` z klasy `Urzadzenie`, ponieważ metoda w klasie bazowej jest oznaczona jako `virtual` (mechanizm polimorfizmu / późnego wiązania). |
| **W którym momencie dane są zapisywane? Co gwarantuje `using`?** | Dane są zapisywane od razu po każdej modyfikacji (`Dodaj`, edycja, `UsunPoId`) oraz przy wyjściu z programu (`0`), a awarie natychmiast w momencie ich wykrycia. Instrukcja `using` gwarantuje automatyczne zamknięcie pliku (`Dispose`) w bloku `finally`, nawet gdyby wystąpił wyjątek. |

---

## 6. Gotowe przepisy na „Modyfikację kodu na żywo” w 2 minuty (pkt 9.3 PDF)

Podczas ostatnich 3 minut obrony prowadzący poprosi Cię o drobną zmianę w kodzie. Poniżej masz 6 najpopularniejszych poleceń i dokładne miejsca, gdzie należy je wykonać:

### Modyfikacja A: „Dodaj sortowanie urządzeń według progu SLA (albo po nazwie)”
1. Otwórz `BazaUrzadzen.cs`, skopiuj metodę `SortujWgKosztu` i zmień nazwę na `SortujWgSla(bool rosnaco = true)`.
2. Zmień tylko warunek porównania wewnątrz pętli:
   ```csharp
   bool warunek = rosnaco
       ? kopia[j].ProgSlaMs > kopia[j + 1].ProgSlaMs
       : kopia[j].ProgSlaMs < kopia[j + 1].ProgSlaMs;
   ```
3. Wywołaj ją w `MenuGlowne.cs` w metodzie `PokazBazeUrzadzen()`.

### Modyfikacja B: „Dodaj nową opcję w menu: filtruj urządzenia droższe niż podana kwota”
1. W `MenuGlowne.cs` w `PokazMenu()` dopisz linię: `Console.WriteLine(" 10. Filtruj urzadzenia drozsze niz podana kwota");`.
2. W `WykonajOpcje()` w `switch` dopisz: `case "10": FiltrujPoKoszcie(); break;`.
3. Na dole `MenuGlowne.cs` dopisz krótką metodę:
   ```csharp
   private void FiltrujPoKoszcie()
   {
       decimal prog = PomocnikKonsoli.WczytajKwote("Minimalny koszt (PLN): ", 0m, Urzadzenie.MaxKosztZakupu);
       List<Urzadzenie> wynik = [];
       foreach (Urzadzenie u in _baza.PobierzWszystkie())
       {
           if (u.KosztZakupu >= prog) wynik.Add(u);
       }
       RysujTabele(wynik);
       PomocnikKonsoli.CzekajNaEnter();
   }
   ```

### Modyfikacja C: „Dodaj nową wartość do `enum KategoriaUrzadzenia`, np. `Drukarka = 4`”
1. W `Modele.cs` w `enum KategoriaUrzadzenia` dopisz `Drukarka = 4`.
2. W `PomocnikKonsoli.cs` w metodzie `WczytajKategorie()` zmień tekst na `1 - Siec | 2 - Serwer | 3 - CCTV | 4 - Drukarka` oraz zakres w `WczytajLiczbeCalkowita` z `(1, 3)` na `(1, 4)`.
3. W `BazaUrzadzen.cs` w `ObliczKosztyWgKategorii()` dopisz w słowniku `{ KategoriaUrzadzenia.Drukarka, 0m }`. Gotowe!

### Modyfikacja D: „Dodaj nowe pole do klasy `Urzadzenie` (np. `Lokalizacja`) z zapisem i odczytem z pliku”
1. W `Modele.cs` w `Urzadzenie` dodaj właściwość `public string Lokalizacja { get; set; } = "Serwerownia";` i ustaw ją w konstruktorze (możesz dać parametr domyślny `string lokalizacja = "Serwerownia"`!).
2. W `BazaUrzadzen.cs` w `ZapiszDoPliku()` dopisz na końcu wiersza `{SeparatorCsv}{u.Lokalizacja}`.
3. W `BazaUrzadzen.cs` w `ParsujLinieUrzadzenia()` obsłuż 7 kolumn (lub 6 dla starych wierszy: `string lok = pola.Length >= 7 ? pola[6].Trim() : "Serwerownia";`).
4. W `MenuGlowne.cs` w `DodajNoweUrzadzenie()` wczytaj `string lok = PomocnikKonsoli.WczytajTekst("Lokalizacja: ");`.

### Modyfikacja E: „Dodaj walidację, że koszt zakupu musi być ściśle dodatni (> 0 PLN)”
1. W `MenuGlowne.cs` w `DodajNoweUrzadzenie()` oraz `EdytujIstniejaceUrzadzenie()` zmień drugi argument w `PomocnikKonsoli.WczytajKwote(..., 0m, ...)` z `0m` na `0.01m`!

### Modyfikacja F: „Zmień format tabeli (np. szerokość kolumny nazwy lub 1 miejsce po przecinku)”
1. W `MenuGlowne.cs` w metodzie `RysujTabele()` zmień `{u.KosztZakupu,10:F2}` na `{u.KosztZakupu,10:F1}` (1 miejsce po przecinku) lub zmień szerokość w `SkrocTekst(u.Nazwa, 25)` i `{nazwa,-25}` wraz z kreskami nagłówka.

---

## 7. Scenariusz 3–4 minutowej prezentacji oraz instrukcja oddania ZIP

### Gotowy plan prezentacji na zajęciach (3–4 minuty)
1. **Wstęp (20 s):** *„Mój projekt to NMS_Monitor – konsolowy system dla administratora sieci i CCTV łączący ewidencję sprzętu i kosztów w pliku CSV z aktywnym badaniem dostępności ICMP Ping i rejestracją awarii.”*
2. **Pokaz bazy i sortowania (45 s):** Uruchom program (widać wczytane 16 rekordów z `devices.txt`). Wybierz **`1`** (tabela urządzeń), a następnie wpisz **`M`** – pokaż własne sortowanie bąbelkowe malejąco wg kosztu.
3. **Pokaz odporności na błędne dane i zapisu (60 s):** Wybierz **`2`** (Dodaj urządzenie). Celowo wpisz pustą nazwę (pokaż komunikat błędu), błędny adres IP `999.1.1.1` (pokaż walidację oktetów), a potem dodaj poprawne urządzenie z adresem `127.0.0.1` i otwórz plik `devices.txt`, aby pokazać, że rekord zapisał się na końcu pliku z kropką dziesiętną (`InvariantCulture`).
4. **Pokaz Ping, Live Dashboard i logów awarii (60 s):** Wybierz **`8`** (`Live Dashboard`) – pokaż na żywo trzy kolory statusów: zielony `ONLINE` (`127.0.0.1`, `8.8.8.8`), żółty `WYS. PING` (`1.1.1.1` z progiem SLA 2 ms) i czerwony `OFFLINE` (`192.0.2.x`) oraz dolną sekcję ostatnich incydentów ze stosu. Naciśnij **`Q`**, wybierz **`9`** (statystyki `decimal` z krotki, słownik `Dictionary` wg kategorii i stos LIFO) oraz pokaż utworzony plik `awarie.log`.

### Jak przygotować archiwum ZIP do oddania (zgodnie z punktem 7 i 13 PDF)
Przed spakowaniem projektu do archiwum `PP_Projekt_Nazwisko_Imie.zip` pamiętaj, aby **nie dołączać folderów `bin` oraz `obj`** (są one generowane automatycznie podczas kompilacji). W archiwum powinny znaleźć się:
- `NMS_Monitor.sln`
- `README.md` (oraz opcjonalnie dla Ciebie lub prowadzącego `KARTA_PROJEKTU.md` i `DOKUMENTACJA_SZCZEGOLOWA.md`)
- folder `NMS_Monitor/` zawierający: `NMS_Monitor.csproj`, 6 plików `.cs`, `devices.txt` (16 rekordów) oraz opcjonalnie `awarie.log`.
