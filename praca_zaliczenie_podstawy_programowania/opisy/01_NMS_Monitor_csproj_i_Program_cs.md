# Opis linijka po linijce: `NMS_Monitor.csproj` oraz `Program.cs`

Powiązane pliki źródłowe:
- [NMS_Monitor.csproj](file:///c:/Users/Dawid/Desktop/praca_zaliczenie_podstawy_programowania/NMS_Monitor/NMS_Monitor.csproj)
- [Program.cs](file:///c:/Users/Dawid/Desktop/praca_zaliczenie_podstawy_programowania/NMS_Monitor/Program.cs)

---

## Część 1: Plik projektu `NMS_Monitor/NMS_Monitor.csproj` (linie 1–11)

Plik `.csproj` (C# Project) jest napisany w języku znaczników XML. Nie jest to kod wykonywany podczas działania aplikacji, lecz **instrukcja dla kompilatora .NET (`dotnet build`) oraz środowiska Visual Studio**, mówiąca jak zbudować nasz program.

### Linia 1
```xml
<Project Sdk="Microsoft.NET.Sdk">
```
- **Co robi:** Otwiera główny element pliku projektu i informuje system budowania MSBuild, że korzystamy ze standardowego zestawu narzędzi SDK firmy Microsoft (`Microsoft.NET.Sdk`).
- **Jak działa:** Dzięki atrybutowi `Sdk="Microsoft.NET.Sdk"` kompilator automatycznie dołącza wszystkie pliki `.cs` znajdujące się w folderze `NMS_Monitor/` – nie musimy ręcznie wypisywać nazw plików w projekcie.
- **Odwołania:** Zamykany w linii 11 przez `</Project>`. Odwołuje się do zainstalowanego w systemie zestawu `.NET 11 SDK`.

### Linia 2
*(Pusta linia)* – odstęp poprawiający czytelność pliku XML.

### Linia 3
```xml
  <PropertyGroup>
```
- **Co robi:** Otwiera grupę ustawień (właściwości kompilacji) projektu.
- **Jak działa:** Wewnątrz znacznika `<PropertyGroup>` umieszczamy parametry określające wersję .NET, wersję języka C# i typ programu.
- **Odwołania:** Zamykany w linii 9 przez `</PropertyGroup>`.

### Linia 4
```xml
    <OutputType>Exe</OutputType>
```
- **Co robi:** Określa, że wynikiem kompilacji ma być wykonywalny program (`Exe` – aplikacja konsolowa), a nie np. sama biblioteka klas (`Library` / `.dll`).
- **Jak działa:** Każe kompilatorowi poszukać w kodzie punktu startowego `static void Main(...)` (który znajduje się u nas w `Program.cs` w linii 7) i wygenerować plik `NMS_Monitor.exe`.
- **Odwołania:** Wymaga istnienia metody `Main` w `Program.cs`.

### Linia 5
```xml
    <TargetFramework>net11.0</TargetFramework>
```
- **Co robi:** Ustawia docelową platformę uruchomieniową na najnowszy **.NET 11.0**.
- **Jak działa:** Udostępnia programowi wszystkie klasy biblioteki standardowej z .NET 11 (takie jak `Console`, `File`, `List<T>`, `Stack<T>`, `Ping`).
- **Odwołania:** Powoduje utworzenie folderu wyjściowego `bin/Debug/net11.0/`.

### Linia 6
```xml
    <LangVersion>15.0</LangVersion>
```
- **Co robi:** Jawnie ustawia wersję języka programowania na **C# 15.0**.
- **Jak działa:** Pozwala używać nowoczesnych udogodnień składni C#, takich jak deklaracja przestrzeni nazw dla całego pliku (`namespace NMS_Monitor;`), wyrażenia kolekcji (`[]`) czy wyrażenia `switch` (`=>`).

### Linia 7
```xml
    <ImplicitUsings>enable</ImplicitUsings>
```
- **Co robi:** Włącza automatyczne (domyślne) importowanie najpopularniejszych przestrzeni nazw w każdym pliku `.cs`.
- **Jak działa:** Kompilator sam dopisuje w tle m.in. `using System;`, `using System.IO;` oraz `using System.Collections.Generic;`. Dzięki temu w naszych plikach `.cs` możemy od razu pisać `Console.WriteLine(...)`, `File.Exists(...)`, `List<Urzadzenie>` czy `DateTime` bez powtarzania tych samych `using` na górze każdego pliku!

### Linia 8
```xml
    <Nullable>disable</Nullable>
```
- **Co robi:** Wyłącza rygorystyczne ostrzeżenia o typach dopuszczających wartość `null` (tzw. *Nullable Reference Types*).
- **Jak działa:** Dla początkującego programisty ostrzeżenia typu `CS8600` przy zwykłym `Console.ReadLine()` bywają mylące. Ustawienie `disable` sprawia, że kompilacja kończy się czystym wynikiem `0 ostrzeżeń`, a bezpieczeństwo przed `null` zapewniamy jawnie w naszym kodzie (np. przez `?? ""` i `string.IsNullOrWhiteSpace`).

### Linia 9
```xml
  </PropertyGroup>
```
- **Co robi:** Zamyka grupę właściwości otwartą w linii 3.

### Linia 10
*(Pusta linia)* – odstęp wizualny.

### Linia 11
```xml
</Project>
```
- **Co robi:** Zamyka główny znacznik `<Project>` otwarty w linii 1 i kończy plik projektu.

---

## Część 2: Plik `NMS_Monitor/Program.cs` (linie 1–38)

To **punkt wejścia całego programu** – od tego pliku system operacyjny zaczyna wykonywanie naszej aplikacji.

### Linia 1
```csharp
using System.Text;
```
- **Co robi:** Dołącza przestrzeń nazw `System.Text` z biblioteki standardowej .NET.
- **Jak działa:** Udostępnia klasę `Encoding` (kodowanie znaków), która nie jest dołączana automatycznie przez `ImplicitUsings`.
- **Odwołania:** Używana w liniach 9 i 10 (`Encoding.UTF8`).

### Linia 2
*(Pusta linia)* – oddziela sekcję importów `using` od deklaracji przestrzeni nazw.

### Linia 3
```csharp
namespace NMS_Monitor;
```
- **Co robi:** Umieszcza wszystko z tego pliku we wspólnej przestrzeni nazw `NMS_Monitor` (składnia *file-scoped namespace* ze średnikiem na końcu, bez dodatkowych nawiasów klamrowych).
- **Jak działa:** Wszystkie nasze 6 plików `.cs` mają na górze `namespace NMS_Monitor;`. Dzięki temu klasa `Program` od razu „widzi” klasy `BazaUrzadzen`, `MonitorSieci` i `MenuGlowne` z pozostałych plików bez żadnych dodatkowych `using`.
- **Odwołania:** Wspólna przestrzeń nazw z plikami `Modele.cs`, `BazaUrzadzen.cs`, `MonitorSieci.cs`, `PomocnikKonsoli.cs` oraz `MenuGlowne.cs`.

### Linia 4
*(Pusta linia)* – odstęp przed deklaracją klasy.

### Linia 5
```csharp
class Program
```
- **Co robi:** Deklaruje klasę `Program`, będącą kontenerem na metodę startową `Main` i pomocniczą metodę wyszukiwania ścieżki pliku.
- **Jak działa:** W C# każda metoda musi znajdować się wewnątrz jakiejś klasy lub struktury. Brak słowa `public` oznacza domyślną widoczność `internal` (widoczna wewnątrz naszego projektu).

### Linia 6
```csharp
{
```
- **Co robi:** Otwiera ciało klasy `Program` (zamykane w linii 38).

### Linia 7
```csharp
    static void Main(string[] args)
```
- **Co robi:** Deklaruje główną metodę startową programu (`Main`), którą system uruchamia automatycznie po włączeniu `NMS_Monitor.exe`.
- **Jak działa:**
  - `static` – metoda należy do samej klasy `Program`, więc środowisko .NET może ją wywołać bez wcześniejszego tworzenia obiektu `new Program()`.
  - `void` – metoda nie zwraca żadnej wartości po zakończeniu.
  - `string[] args` – tablica tekstów przechowująca ewentualne argumenty przekazane przy uruchomieniu z wiersza poleceń (standardowy nagłówek metody `Main`).
- **Odwołania:** Spełnia wymaganie **W7** z PDF (metoda `Main` liczy zaledwie 17 linii razem z klamrami – poniżej limitu 20 linii).

### Linia 8
```csharp
    {
```
- **Co robi:** Otwiera ciało metody `Main` (zamykane w linii 23).

### Linia 9
```csharp
        Console.OutputEncoding = Encoding.UTF8;
```
- **Co robi:** Ustawia kodowanie tekstu wyświetlanego w oknie konsoli na standard `UTF-8`.
- **Jak działa:** Przypisuje obiekt `Encoding.UTF8` (z przestrzeni `System.Text` z linii 1) do właściwości statycznej `OutputEncoding` klasy systemowej `System.Console`. Zapobiega to wyświetlaniu „krzaków” zamiast znaków specjalnych w terminalu Windows.

### Linia 10
```csharp
        Console.InputEncoding = Encoding.UTF8;
```
- **Co robi:** Ustawia kodowanie tekstu wpisywanego z klawiatury przez użytkownika na `UTF-8`.
- **Jak działa:** Dzięki temu znaki wpisywane przez `Console.ReadLine()` (np. w nazwach urządzeń) są poprawnie interpretowane w kodowaniu UTF-8.

### Linia 11
```csharp
        Console.Title = "NMS_Monitor - System Monitorowania Sieci i CCTV (.NET 11)";
```
- **Co robi:** Ustawia napis na górnym pasku tytułu okna konsoli Windows.
- **Jak działa:** Przypisuje łańcuch znaków (`string`) do właściwości `Console.Title`.

### Linia 12
*(Pusta linia)* – oddziela konfigurację okna konsoli od ustalania ścieżek plików.

### Linia 13
```csharp
        string sciezkaBazy = UstaliSciezkePliku(BazaUrzadzen.DomyslnyPlikUrzadzen);
```
- **Co robi:** Wyznacza ścieżkę do pliku z bazą urządzeń (`devices.txt`) i zapisuje ją w zmiennej tekstowej `sciezkaBazy`.
- **Jak działa:** Pobiera stałą `BazaUrzadzen.DomyslnyPlikUrzadzen` (która ma wartość `"devices.txt"`), przekazuje ją jako argument do metody `UstaliSciezkePliku(...)` zdefiniowanej niżej w linii 26 i odbiera gotową ścieżkę.
- **Odwołania:** Odwołuje się do stałej `DomyslnyPlikUrzadzen` z pliku `BazaUrzadzen.cs` (linia 8) oraz metody `UstaliSciezkePliku` z linii 26 tego pliku.

### Linia 14
```csharp
        string katalog = Path.GetDirectoryName(Path.GetFullPath(sciezkaBazy)) ?? ".";
```
- **Co robi:** Wyciąga samą ścieżkę folderu, w którym leży plik `devices.txt`, aby dokładnie w tym samym folderze zapisać również plik `awarie.log`.
- **Jak działa:**
  1. `Path.GetFullPath(sciezkaBazy)` zamienia ścieżkę względną (np. `"NMS_Monitor\\devices.txt"`) na pełną ścieżkę bezwzględną (np. `"C:\\...\\NMS_Monitor\\devices.txt"`).
  2. `Path.GetDirectoryName(...)` odcina nazwę pliku i zwraca sam katalog (`"C:\\...\\NMS_Monitor"`).
  3. Operator `?? "."` (tzw. operator koalescencji null) oznacza: *jeśli jakimś cudem wynik byłby pusty (`null`), użyj bieżącego katalogu `"."`*.
- **Odwołania:** Korzysta z klasy `System.IO.Path` oraz zmiennej `sciezkaBazy` z linii 13.

### Linia 15
```csharp
        string sciezkaLogow = Path.Combine(katalog, BazaUrzadzen.DomyslnyPlikLogow);
```
- **Co robi:** Łączy ścieżkę folderu `katalog` z nazwą pliku dziennika awarii (`"awarie.log"`).
- **Jak działa:** `Path.Combine` bezpiecznie skleja folder z nazwą pliku, wstawiając odpowiedni ukośnik systemowy (`\` na Windowsie, `/` na Linuksie).
- **Odwołania:** Odwołuje się do zmiennej `katalog` (linia 14) oraz stałej `BazaUrzadzen.DomyslnyPlikLogow` z pliku `BazaUrzadzen.cs` (linia 9).

### Linia 16
*(Pusta linia)* – oddziela przygotowanie ścieżek od tworzenia głównych obiektów aplikacji.

### Linia 17
```csharp
        BazaUrzadzen baza = new BazaUrzadzen(sciezkaBazy, sciezkaLogow);
```
- **Co robi:** Tworzy w pamięci obiekt repozytorium `baza` klasy `BazaUrzadzen`, przekazując mu ścieżki do obu plików.
- **Jak działa:** Słowo kluczowe `new` rezerwuje pamięć na nowy obiekt i wywołuje konstruktor `public BazaUrzadzen(string sciezkaPliku, string sciezkaLogow)` z pliku `BazaUrzadzen.cs` (linie 19–23), inicjalizując pustą listę urządzeń i pusty stos incydentów.
- **Odwołania:** Klasa i konstruktor w `BazaUrzadzen.cs` (linie 6, 19–23).

### Linia 18
```csharp
        baza.WczytajZPliku();
```
- **Co robi:** Wczytuje zapisane wcześniej urządzenia z pliku `devices.txt` do listy w pamięci obiektu `baza`.
- **Jak działa:** Wywołuje metodę `WczytajZPliku()` na obiekcie `baza`. Jeśli plik istnieje, odczytuje i waliduje wszystkie jego wiersze; jeśli plik nie istnieje przy pierwszym uruchomieniu, kończy się bez błędu.
- **Odwołania:** Metoda `BazaUrzadzen.WczytajZPliku()` w `BazaUrzadzen.cs` (linie 172–200). Realizuje wymaganie **W10** (odczyt danych przy starcie).

### Linia 19
*(Pusta linia)* – odstęp wizualny.

### Linia 20
```csharp
        MonitorSieci monitor = new MonitorSieci(baza);
```
- **Co robi:** Tworzy obiekt `monitor` klasy `MonitorSieci`, odpowiedzialny za wysyłanie pakietów ICMP Ping.
- **Jak działa:** Przekazuje do konstruktora referencję do obiektu `baza` (kompozycja / wstrzyknięcie zależności). Dzięki temu, gdy `monitor` wykryje awarię lub powrót urządzenia do pracy, może od razu wywołać `_baza.ZarejestrujIncydent(...)`.
- **Odwołania:** Konstruktor `MonitorSieci(BazaUrzadzen baza)` w `MonitorSieci.cs` (linie 12–15).

### Linia 21
```csharp
        MenuGlowne menu = new MenuGlowne(baza, monitor);
```
- **Co robi:** Tworzy obiekt `menu` klasy `MenuGlowne`, który obsługuje interfejs tekstowy użytkownika.
- **Jak działa:** Przekazuje do konstruktora zarówno obiekt `baza` (do operacji CRUD, sortowania i raportów), jak i obiekt `monitor` (do wywoływania Pingów i Live Dashboardu).
- **Odwołania:** Konstruktor `MenuGlowne(BazaUrzadzen baza, MonitorSieci monitor)` w `MenuGlowne.cs` (linie 12–16).

### Linia 22
```csharp
        menu.Uruchom();
```
- **Co robi:** Uruchamia główną pętlę programu (menu tekstowe).
- **Jak działa:** Sterowanie programu wchodzi do metody `Uruchom()` w klasie `MenuGlowne` i pozostaje tam tak długo, aż użytkownik wybierze opcję `0` (zakończenie pracy).
- **Odwołania:** Metoda `MenuGlowne.Uruchom()` w `MenuGlowne.cs` (linie 18–30).

### Linia 23
```csharp
    }
```
- **Co robi:** Zamyka metodę `Main`. Gdy `menu.Uruchom()` w linii 22 dobiegnie końca, program dochodzi tutaj i kończy swoje działanie.

### Linia 24
*(Pusta linia)* – odstęp między metodami.

### Linia 25
```csharp
    // Pomocnicze wyszukanie pliku danych niezaleznie od tego, czy uruchomiono z VS (F5) czy z konsoli
```
- **Co robi:** Komentarz jednoliniowy wyjaśniający rolę poniższej metody (ignorowany przez kompilator).

### Linia 26
```csharp
    static string UstaliSciezkePliku(string nazwaPliku)
```
- **Co robi:** Deklaruje metodę pomocniczą, która przyjmuje nazwę pliku (np. `"devices.txt"`) i zwraca najlepszą ścieżkę dostępu do tego pliku (`string`).
- **Jak działa:** Jest oznaczona jako `static`, ponieważ jest wywoływana bezpośrednio ze statycznej metody `Main` (linia 13).
- **Odwołania:** Wywoływana w linii 13 pliku `Program.cs`.

### Linia 27
```csharp
    {
```
- **Co robi:** Otwiera ciało metody `UstaliSciezkePliku`.

### Linia 28
```csharp
        if (File.Exists(nazwaPliku)) return nazwaPliku;
```
- **Co robi:** Sprawdza w pierwszej kolejności, czy plik `devices.txt` leży bezpośrednio w aktualnym katalogu roboczym.
- **Jak działa:** `File.Exists(...)` zwraca `true`, jeśli plik istnieje na dysku (np. gdy uruchomisz program będąc bezpośrednio wewnątrz folderu `NMS_Monitor/`). Wtedy `return nazwaPliku;` natychmiast kończy metodę i zwraca `"devices.txt"`.
- **Odwołania:** Klasa `System.IO.File`.

### Linia 29
*(Pusta linia)* – odstęp między kolejnymi sprawdzeniami lokalizacji.

### Linia 30
```csharp
        string wProjekcie = Path.Combine("NMS_Monitor", nazwaPliku);
```
- **Co robi:** Buduje ścieżkę `"NMS_Monitor\devices.txt"`.
- **Jak działa:** Przydatne, gdy uruchamiasz program z nadrzędnego katalogu rozwiązania poleceniem `dotnet run --project NMS_Monitor`.

### Linia 31
```csharp
        if (File.Exists(wProjekcie)) return wProjekcie;
```
- **Co robi:** Jeśli plik istnieje pod ścieżką `"NMS_Monitor\devices.txt"`, od razu zwraca tę ścieżkę.

### Linia 32
*(Pusta linia)* – odstęp wizualny.

### Linia 33
```csharp
        string wyzejZBin = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", nazwaPliku);
```
- **Co robi:** Buduje ścieżkę cofającą się o 3 foldery w górę względem miejsca położenia pliku `.exe`.
- **Jak działa:** Gdy w Visual Studio klikasz zieloną strzałkę `F5`, plik `.exe` uruchamia się z folderu `NMS_Monitor\bin\Debug\net11.0\`. Trzy kroki w górę (`".."`, `".."`, `".."`) prowadzą z `net11.0` → `Debug` → `bin` prosto do folderu projektu `NMS_Monitor\`, gdzie leży właściwy plik `devices.txt`!
- **Odwołania:** Właściwość systemowa `System.AppContext.BaseDirectory`.

### Linia 34
```csharp
        if (File.Exists(wyzejZBin)) return Path.GetFullPath(wyzejZBin);
```
- **Co robi:** Jeśli znalazł plik 3 poziomy wyżej od folderu `bin`, zamienia ścieżkę z kropkami `..` na czystą pełną ścieżkę (`Path.GetFullPath`) i ją zwraca.

### Linia 35
*(Pusta linia)* – odstęp wizualny.

### Linia 36
```csharp
        return nazwaPliku;
```
- **Co robi:** Zwraca domyślną nazwę `"devices.txt"`, jeśli żaden z powyższych plików jeszcze nie istnieje (czyli np. przy zupełnie pierwszym uruchomieniu po skasowaniu pliku).
- **Jak działa:** Dzięki temu przy pierwszym zapisie nowy plik `devices.txt` zostanie utworzony w bieżącym katalogu.

### Linia 37
```csharp
    }
```
- **Co robi:** Zamyka ciało metody `UstaliSciezkePliku`.

### Linia 38
```csharp
}
```
- **Co robi:** Zamyka ciało klasy `Program` (otwartej w linii 6) i kończy plik `Program.cs`.
