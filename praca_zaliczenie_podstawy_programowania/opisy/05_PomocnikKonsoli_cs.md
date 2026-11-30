# Opis linijka po linijce: `PomocnikKonsoli.cs` (linie 1–156)

Powiązany plik źródłowy: [PomocnikKonsoli.cs](file:///c:/Users/Dawid/Desktop/praca_zaliczenie_podstawy_programowania/NMS_Monitor/PomocnikKonsoli.cs)

Klasa statyczna `PomocnikKonsoli` zawiera **wielokrotnego użytku metody wczytujące i walidujące dane od użytkownika** (wymagania **W8** oraz **W9**) oraz funkcje pomocnicze do kolorowania i formatowania tekstu w konsoli.

---

## Sekcja 1: Nagłówek i wczytywanie tekstu `WczytajTekst` (linie 1–26)

### Linia 1
```csharp
using System.Globalization;
```
- **Co robi:** Importuje przestrzeń nazw `System.Globalization` potrzebną przy parsowaniu kwot `decimal` w linii 52 (`NumberStyles`, `CultureInfo.InvariantCulture`).

### Linia 2
*(Pusta linia)* – odstęp wizualny.

### Linia 3
```csharp
namespace NMS_Monitor;
```
- **Co robi:** Umieszcza klasę w przestrzeni nazw `NMS_Monitor`.

### Linia 4
*(Pusta linia)* – odstęp wizualny.

### Linia 5
```csharp
// Wielokrotnego uzytku metody walidacji wejscia oraz formatowania konsoli (wymagania W8, W9)
```
- **Co robi:** Komentarz wyjaśniający rolę klasy.

### Linia 6
```csharp
public static class PomocnikKonsoli
```
- **Co robi:** Deklaruje publiczną klasę statyczną (`static class`).
- **Jak działa:** Klasa statyczna nie posiada własnych pól obiektowych i nie tworzy się jej przez `new PomocnikKonsoli()` – wszystkie jej metody wywołujemy bezpośrednio przez nazwę klasy, np. `PomocnikKonsoli.WczytajTekst(...)`.

### Linia 7
```csharp
{
```
- **Co robi:** Otwiera ciało klasy `PomocnikKonsoli` (zamykane w linii 156).

### Linie 8–25
```csharp
    public static string WczytajTekst(string komunikat)
    {
        string tekst;
        bool poprawne = false;
        do
        {
            Console.Write(komunikat);
            tekst = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(tekst))
                WypiszKolorowo("Blad: pole nie moze byc puste.", ConsoleColor.Red);
            else if (tekst.Contains(BazaUrzadzen.SeparatorCsv))
                WypiszKolorowo($"Blad: tekst nie moze zawierac znaku '{BazaUrzadzen.SeparatorCsv}'.", ConsoleColor.Red);
            else
                poprawne = true;
        } while (!poprawne);

        return tekst.Trim();
    }
```
- **Co robi:** Wyświetla pytanie `komunikat`, wczytuje napis z klawiatury i powtarza pytanie aż do otrzymania poprawnego tekstu.
- **Jak działa linia po linii:**
  - Linie 10–11: deklaruje zmienną na wpisany tekst oraz flagę `poprawne = false`.
  - Linie 12 i 22 (`do { ... } while (!poprawne);`): pętla `do...while` wykonuje ciało przynajmniej jeden raz, a jeśli `poprawne` nadal jest `false` (`!poprawne == true`), pyta użytkownika ponownie (wymaganie **W4**).
  - Linia 14: `Console.Write(komunikat)` wyświetla pytanie bez przechodzenia do nowej linii, aby kursor mrugał tuż obok dwukropka.
  - Linia 15: `Console.ReadLine() ?? ""` pobiera wpisaną linię; gdyby strumień zwrócił `null` (np. `Ctrl+Z`), operator `??` zamienia go na pusty napis `""`.
  - Linie 16–17: odrzuca napis pusty lub złożony z samych spacji/tabulatorów.
  - Linie 18–19: odrzuca napis zawierający znak średnika `';'` (`BazaUrzadzen.SeparatorCsv`), ponieważ średnik uszkodziłby podział kolumn w pliku CSV `devices.txt`!
  - Linie 20–21: jeśli oba testy przeszły pomyślnie, ustawia `poprawne = true`, co pozwala wyjść z pętli.
  - Linia 24: zwraca oczyszczony ze skrajnych spacji napis `tekst.Trim()`.
- **Odwołania:** Używana w `MenuGlowne.cs` przy dodawaniu (linia 137), edycji (linia 163) i wyszukiwaniu (linia 203); odwołuje się do `BazaUrzadzen.SeparatorCsv` (`BazaUrzadzen.cs`, linia 10) i `WypiszKolorowo` (linia 130).

### Linia 26
*(Pusta linia)* – odstęp wizualny.

---

## Sekcja 2: Wczytywanie liczb całkowitych i kwot `decimal` (linie 27–65)

### Linie 27–42
```csharp
    public static int WczytajLiczbeCalkowita(string komunikat, int min, int max)
    {
        int wartosc;
        bool poprawne = false;
        do
        {
            Console.Write(komunikat);
            string wejscie = Console.ReadLine() ?? "";
            if (int.TryParse(wejscie.Trim(), out wartosc) && wartosc >= min && wartosc <= max)
                poprawne = true;
            else
                WypiszKolorowo($"Blad: podaj liczbe calkowita z zakresu {min} - {max}.", ConsoleColor.Red);
        } while (!poprawne);

        return wartosc;
    }
```
- **Co robi:** Bezpiecznie wczytuje liczbę całkowitą `int` mieszczącą się w zadanym przedziale od `min` do `max`.
- **Jak działa:**
  - Linia 35: `int.TryParse(wejscie.Trim(), out wartosc)` próbuje zamienić tekst na liczbę całkowitą **bez rzucania wyjątku** (nawet gdy użytkownik wpisze `"abc"` lub zbyt wielką liczbę). Jeśli konwersja się uda **oraz** `wartosc >= min && wartosc <= max`, ustawia `poprawne = true`.
  - Linia 38: w przypadku błędu wypisuje czytelny czerwony komunikat podający dokładny oczekiwany zakres `min - max`.
  - Linia 41: zwraca zweryfikowaną liczbę `wartosc`.
- **Odwołania:** Wywoływana w linii 126 poniżej (`WczytajKategorie`) oraz wielokrotnie w `MenuGlowne.cs` do wczytywania progu SLA, ID urządzenia, trybu pingu oraz liczby pakietów w serii (linie 140, 154, 166, 179, 221, 229, 239).

### Linia 43
*(Pusta linia)* – odstęp wizualny.

### Linie 44–64
```csharp
    public static decimal WczytajKwote(string komunikat, decimal min, decimal max)
    {
        decimal kwota;
        bool poprawne = false;
        do
        {
            Console.Write(komunikat);
            string wejscie = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
            if (decimal.TryParse(wejscie, NumberStyles.Number, CultureInfo.InvariantCulture, out kwota)
                && kwota >= min && kwota <= max)
            {
                poprawne = true;
            }
            else
            {
                WypiszKolorowo($"Blad: podaj poprawna kwote z zakresu {min:F2} - {max:F2} PLN.", ConsoleColor.Red);
            }
        } while (!poprawne);

        return Math.Round(kwota, 2);
    }
```
- **Co robi:** Wczytuje kwotę pieniężną typu `decimal` z zadanego zakresu `min` – `max`, akceptując zarówno przecinek, jak i kropkę dziesiętną.
- **Jak działa:**
  - Linia 51: `.Replace(',', '.')` zamienia ewentualny polski przecinek (np. `"499,90"`) na kropkę (`"499.90"`).
  - Linie 52–53: `decimal.TryParse` parsuje napis w uniwersalnym formacie `CultureInfo.InvariantCulture` i sprawdza przedział `min..max`.
  - Linia 63: `Math.Round(kwota, 2)` zaokrągla wynik do 2 miejsc po przecinku (groszy), gdyby użytkownik wpisał np. `10.999`.
- **Odwołania:** Używana w `MenuGlowne.cs` przy dodawaniu i edycji kosztu sprzętu (linie 141 i 167).

### Linia 65
*(Pusta linia)* – odstęp wizualny.

---

## Sekcja 3: Wczytywanie i walidacja adresu IPv4 oraz kategorii (linie 66–129)

### Linie 66–80
```csharp
    public static string WczytajAdresIp(string komunikat)
    {
        string ip;
        bool poprawne;
        do
        {
            Console.Write(komunikat);
            ip = (Console.ReadLine() ?? "").Trim();
            poprawne = WalidujAdresIp(ip, out string blad);
            if (!poprawne)
                WypiszKolorowo($"Blad: {blad}", ConsoleColor.Red);
        } while (!poprawne);

        return ip;
    }
```
- **Co robi:** Pyta użytkownika o adres IPv4 w pętli `do...while`, sprawdzając go metodą `WalidujAdresIp` z linii 83.
- **Jak działa:** W linii 74 wywołuje `WalidujAdresIp(ip, out string blad)`. Jeśli adres jest nieprawidłowy (`!poprawne`), parametr `out string blad` zawiera dokładną przyczynę błędu (np. że oktet przekracza 255), którą linia 76 wypisuje na czerwono.
- **Odwołania:** Wywoływana w `MenuGlowne.cs` (linie 138 i 164).

### Linia 81
*(Pusta linia)* – odstęp wizualny.

### Linia 82
```csharp
    // Parsowanie i walidacja adresu IPv4 przy uzyciu Split, char.IsDigit i TryParse (wymaganie W8)
```
- **Co robi:** Komentarz podkreślający użycie operacji na łańcuchach znaków i znakach `char` zgodnie z wymaganiem **W8**.

### Linie 83–121
```csharp
    public static bool WalidujAdresIp(string ip, out string komunikatBledu)
    {
        komunikatBledu = "";
        if (string.IsNullOrWhiteSpace(ip))
        {
            komunikatBledu = "Adres IP nie moze byc pusty.";
            return false;
        }

        string[] oktety = ip.Split('.');
        if (oktety.Length != 4)
        {
            komunikatBledu = "Adres IPv4 musi skladac sie z 4 czesci oddzielonych kropkami (np. 192.168.1.1).";
            return false;
        }

        foreach (string oktet in oktety)
        {
            if (oktet.Length == 0 || oktet.Length > 3)
            {
                komunikatBledu = "Kazdy oktet adresu IP musi miec od 1 do 3 cyfr.";
                return false;
            }
            foreach (char znak in oktet)
            {
                if (!char.IsDigit(znak))
                {
                    komunikatBledu = "Adres IPv4 moze zawierac wylacznie cyfry i kropki.";
                    return false;
                }
            }
            if (!int.TryParse(oktet, out int liczba) || liczba < 0 || liczba > 255)
            {
                komunikatBledu = "Kazdy oktet adresu IP musi miescic sie w przedziale 0 - 255.";
                return false;
            }
        }
        return true;
    }
```
- **Co robi:** Sprawdza, czy przekazany napis `ip` jest poprawnym adresem IPv4 (np. `"192.168.1.10"`).
- **Jak działa krok po kroku:**
  - Linia 85: inicjalizuje pusty tekst błędu `komunikatBledu = ""`.
  - Linie 86–90: sprawdza, czy napis nie jest pusty.
  - Linia 92: `ip.Split('.')` rozbija napis w miejscach kropek na tablicę `oktety` (np. `["192", "168", "1", "10"]`).
  - Linie 93–97: sprawdza, czy części jest dokładnie `4` (odrzuca np. `"192.168.1"` lub `"1.2.3.4.5"`).
  - Linia 99: pętla `foreach` bada po kolei każdy z 4 oktetów:
    - Linie 101–105: sprawdza długość oktetu (`1..3` znaki – odrzuca podwójną kropkę `"192..1.1"` oraz zbyt długie ciągi `"0001"`).
    - Linie 106–113: wewnętrzna pętla `foreach (char znak in oktet)` przegląda pojedyncze znaki i funkcją `char.IsDigit(znak)` upewnia się, że każdy znak to cyfra `0–9` (odrzuca np. znak minus `"-1"` lub litery `"abc"`).
    - Linie 114–118: zamienia oktet przez `int.TryParse` na liczbę całkowitą i sprawdza zakres `0–255` (odrzuca np. `"999"` lub `"256"`).
  - Linia 120: jeśli wszystkie 4 oktety przeszły wszystkie kontrole, zwraca `true`.
- **Odwołania:** Używana w linii 74 powyżej (`WczytajAdresIp`) oraz przy wczytywaniu pliku CSV w `BazaUrzadzen.ParsujLinieUrzadzenia()` (`BazaUrzadzen.cs`, linia 210).

### Linia 122
*(Pusta linia)* – odstęp wizualny.

### Linie 123–128
```csharp
    public static KategoriaUrzadzenia WczytajKategorie()
    {
        Console.WriteLine("Wybierz kategorie: 1 - Siec | 2 - Serwer | 3 - CCTV");
        int wybor = WczytajLiczbeCalkowita("Twoj wybor (1-3): ", 1, 3);
        return (KategoriaUrzadzenia)wybor;
    }
```
- **Co robi:** Wyświetla dostępne kategorie sprzętu, wczytuje numer `1`, `2` lub `3` (korzystając z własnej metody `WczytajLiczbeCalkowita` z linii 27) i rzutuje go `(KategoriaUrzadzenia)wybor` na wartość typu `enum KategoriaUrzadzenia` z `Modele.cs`.
- **Odwołania:** Wywoływana w `MenuGlowne.cs` (linie 139 i 165).

### Linia 129
*(Pusta linia)* – odstęp wizualny.

---

## Sekcja 4: Kolory, skracanie napisów i sterowanie ekranem (linie 130–156)

### Linie 130–136
```csharp
    public static void WypiszKolorowo(string tekst, ConsoleColor kolor, bool nowaLinia = true)
    {
        Console.ForegroundColor = kolor;
        if (nowaLinia) Console.WriteLine(tekst);
        else Console.Write(tekst);
        Console.ResetColor();
    }
```
- **Co robi:** Wypisuje podany `tekst` we wskazanym kolorze czcionki `kolor`, a następnie przywraca domyślny kolor konsoli.
- **Jak działa:**
  - Parametr opcjonalny `bool nowaLinia = true` sprawia, że domyślnie tekst kończy się przejściem do nowej linii (`Console.WriteLine`), ale wewnątrz wiersza tabeli możemy przekazać `false` (`MenuGlowne.cs`, linia 130), aby wydrukować kolorowy status bez łamania wiersza (`Console.Write`)!
  - `Console.ResetColor()` (linia 135) jest bardzo ważne – bez niego wszystkie kolejne napisy w programie zostałyby pokolorowane.

### Linia 137
*(Pusta linia)* – odstęp wizualny.

### Linie 138–142
```csharp
    public static string SkrocTekst(string tekst, int maxDlugosc)
    {
        if (string.IsNullOrEmpty(tekst) || tekst.Length <= maxDlugosc) return tekst;
        return tekst.Substring(0, maxDlugosc - 3) + "...";
    }
```
- **Co robi:** Skraca zbyt długie napisy, aby mieściły się idealnie w szerokości kolumny tabeli.
- **Jak działa:** Jeśli napis ma najwyżej `maxDlugosc` znaków (np. 20), zwraca go bez zmian. Jeśli jest dłuższy (np. `"Router-Brzegowy-MikroTik"` – 24 znaki), metoda `Substring(0, 17)` wycina pierwsze 17 znaków i dokleja `"..."`, dając łącznie dokładnie 20 znaków (`"Router-Brzegowy-M..."`).
- **Odwołania:** Wywoływana w `MenuGlowne.RysujTabele()` (`MenuGlowne.cs`, linia 111).

### Linia 143
*(Pusta linia)* – odstęp wizualny.

### Linie 144–148
```csharp
    public static void WyczyscEkran()
    {
        try { if (!Console.IsOutputRedirected) Console.Clear(); }
        catch { }
    }
```
- **Co robi:** Bezpiecznie czyści okno konsoli.
- **Jak działa:** Warunek `!Console.IsOutputRedirected` oraz blok `try...catch` chronią przed wyjątkiem `IOException` w sytuacji, gdy wyjście konsoli jest przekierowane do pliku lub skryptu testowego. W zwykłym oknie terminala normalnie wykonuje `Console.Clear()`.
- **Odwołania:** Wywoływana w `MenuGlowne.Uruchom()` (linia 23) i w każdym cyklu `UruchomLiveDashboard()` (linia 293).

### Linia 149
*(Pusta linia)* – odstęp wizualny.

### Linie 150–155
```csharp
    public static void CzekajNaEnter()
    {
        Console.WriteLine();
        Console.Write("Nacisnij [Enter], aby wrocic do menu...");
        Console.ReadLine();
    }
```
- **Co robi:** Zatrzymuje ekran po wykonaniu wybranej opcji menu, aby użytkownik zdążył spokojnie przeczytać tabelę lub wynik pingu przed ponownym wyczyszczeniem ekranu i narysowaniem menu.

### Linia 156
```csharp
}
```
- **Co robi:** Zamyka klasę `PomocnikKonsoli` i kończy plik `PomocnikKonsoli.cs`.
