# Folder `opisy` – Analiza całego kodu `NMS_Monitor` linijka po linijce

W tym folderze znajduje się kompletne opracowanie **wszystkich 1080 linii kodu i konfiguracji** projektu `NMS_Monitor` (.NET 11 / C# 15). Każda pojedyncza linia każdego pliku została opisana pod kątem:
1. **Co dokładnie robi** (prostym, zrozumiałym językiem),
2. **Jak działa pod spodem** (znaczenie słów kluczowych, operatorów, pętli i typów C#),
3. **Do czego się odwołuje** (powiązania z innymi plikami, klasami, metodami, stałymi i plikami danych).

---

## Kolejność czytania plików w folderze `opisy/`

Najwygodniej otworzyć sobie obok siebie na ekranie plik kodu `.cs` po lewej stronie i odpowiadający mu plik opisu `.md` po prawej stronie:

1. **[01_NMS_Monitor_csproj_i_Program_cs.md](file:///c:/Users/Dawid/Desktop/praca_zaliczenie_podstawy_programowania/opisy/01_NMS_Monitor_csproj_i_Program_cs.md)**
   - Opisuje [NMS_Monitor.csproj](file:///c:/Users/Dawid/Desktop/praca_zaliczenie_podstawy_programowania/NMS_Monitor/NMS_Monitor.csproj) (linie 1–11) oraz [Program.cs](file:///c:/Users/Dawid/Desktop/praca_zaliczenie_podstawy_programowania/NMS_Monitor/Program.cs) (linie 1–38) – konfiguracja kompilatora .NET 11 / C# 15, metoda `Main` i wykrywanie ścieżek plików.
2. **[02_Modele_cs.md](file:///c:/Users/Dawid/Desktop/praca_zaliczenie_podstawy_programowania/opisy/02_Modele_cs.md)**
   - Opisuje [Modele.cs](file:///c:/Users/Dawid/Desktop/praca_zaliczenie_podstawy_programowania/NMS_Monitor/Modele.cs) (linie 1–158) – typy wyliczeniowe `KategoriaUrzadzenia` i `StatusUrzadzenia`, abstrakcyjna klasa bazowa `ElementSieci`, dziedzicząca klasa `Urzadzenie` (pola prywatne, właściwości `get`/`set`, `override`, wyrażenie `switch`) oraz klasa `Incydent`.
3. **[03_BazaUrzadzen_cs.md](file:///c:/Users/Dawid/Desktop/praca_zaliczenie_podstawy_programowania/opisy/03_BazaUrzadzen_cs.md)**
   - Opisuje [BazaUrzadzen.cs](file:///c:/Users/Dawid/Desktop/praca_zaliczenie_podstawy_programowania/NMS_Monitor/BazaUrzadzen.cs) (linie 1–259) – kolekcje `List<Urzadzenie>`, `Stack<Incydent>` i `Dictionary`, metody CRUD, parametr `out`, krotki, sortowanie bąbelkowe $O(n^2)$, statystyki $O(n)$ oraz odczyt i zapis plików `devices.txt` i `awarie.log` z `InvariantCulture`.
4. **[04_MonitorSieci_cs.md](file:///c:/Users/Dawid/Desktop/praca_zaliczenie_podstawy_programowania/opisy/04_MonitorSieci_cs.md)**
   - Opisuje [MonitorSieci.cs](file:///c:/Users/Dawid/Desktop/praca_zaliczenie_podstawy_programowania/NMS_Monitor/MonitorSieci.cs) (linie 1–105) – dwie przeciążone metody `PingujUrzadzenie` (pojedynczy i seryjny ICMP Ping), sprawdzanie progów SLA oraz wykrywanie awarii i powrotów do pracy.
5. **[05_PomocnikKonsoli_cs.md](file:///c:/Users/Dawid/Desktop/praca_zaliczenie_podstawy_programowania/opisy/05_PomocnikKonsoli_cs.md)**
   - Opisuje [PomocnikKonsoli.cs](file:///c:/Users/Dawid/Desktop/praca_zaliczenie_podstawy_programowania/NMS_Monitor/PomocnikKonsoli.cs) (linie 1–156) – wielokrotnego użytku metody wczytujące z pętlami `do...while`, ręczna walidacja oktetów adresu IPv4 (`Split`, `char.IsDigit`, `TryParse`), kolory konsoli i skracanie napisów.
6. **[06_MenuGlowne_cs.md](file:///c:/Users/Dawid/Desktop/praca_zaliczenie_podstawy_programowania/opisy/06_MenuGlowne_cs.md)**
   - Opisuje [MenuGlowne.cs](file:///c:/Users/Dawid/Desktop/praca_zaliczenie_podstawy_programowania/NMS_Monitor/MenuGlowne.cs) (linie 1–353) – główna pętla menu, parametr `ref`, rysowanie wyrównanych tabel, opcje 1–9 oraz ciągły monitoring na żywo **Live Dashboard**.

---

## Mapa odwołań między plikami (kto z czego korzysta?)

```text
Program.cs
 ├── tworzy i wywołuje ──> BazaUrzadzen.WczytajZPliku()        [BazaUrzadzen.cs]
 ├── tworzy             ──> MonitorSieci(baza)                  [MonitorSieci.cs]
 └── tworzy i uruchamia ──> MenuGlowne(baza, monitor).Uruchom() [MenuGlowne.cs]

MenuGlowne.cs
 ├── używa walidacji i kolorów ──> PomocnikKonsoli.*            [PomocnikKonsoli.cs]
 ├── zleca CRUD, sort i raport ──> BazaUrzadzen.*               [BazaUrzadzen.cs]
 ├── zleca pojedynczy/seryjny  ──> MonitorSieci.PingujUrzadzenie[MonitorSieci.cs]
 └── operuje na modelach       ──> ElementSieci, Urzadzenie,    [Modele.cs]
                                   Incydent, enumy

MonitorSieci.cs
 ├── odczytuje IP/SLA i zmienia status ──> Urzadzenie           [Modele.cs]
 └── przy zmianie stanu tworzy Incydent i woła ──> BazaUrzadzen.ZarejestrujIncydent()

BazaUrzadzen.cs
 ├── przechowuje List<Urzadzenie> oraz Stack<Incydent>          [Modele.cs]
 ├── waliduje IP z pliku CSV przez ──> PomocnikKonsoli.WalidujAdresIp()
 ├── czyta i zapisuje bazę CSV     ──> NMS_Monitor/devices.txt
 └── dopisuje historię zdarzeń     ──> NMS_Monitor/awarie.log
```
