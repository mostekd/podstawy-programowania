using System.Globalization;

namespace NMS_Monitor;

// Klasa zarzadzajaca kolekcjami urzadzen, stosem incydentow oraz zapisem do plikow
public class BazaUrzadzen
{
    public const string DomyslnyPlikUrzadzen = "devices.txt";
    public const string DomyslnyPlikLogow = "awarie.log";
    public const char SeparatorCsv = ';';

    private readonly List<Urzadzenie> _urzadzenia = [];
    private readonly Stack<Incydent> _stosIncydentow = new Stack<Incydent>();
    private readonly string _sciezkaPliku;
    private readonly string _sciezkaLogow;

    public int LiczbaUrzadzen { get { return _urzadzenia.Count; } }

    public BazaUrzadzen(string sciezkaPliku, string sciezkaLogow)
    {
        _sciezkaPliku = sciezkaPliku;
        _sciezkaLogow = sciezkaLogow;
    }

    // Zwraca kopie listy, aby chronic prywatna kolekcje przed przypadkowa zmiana z zewnatrz
    public List<Urzadzenie> PobierzWszystkie()
    {
        return new List<Urzadzenie>(_urzadzenia);
    }

    // Pobiera najnowsze incydenty ze stosu LIFO (parametr opcjonalny W7)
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

    public int WygenerujNoweId()
    {
        int maxId = 0;
        foreach (Urzadzenie u in _urzadzenia)
        {
            if (u.Id > maxId) maxId = u.Id;
        }
        return maxId + 1;
    }

    public void Dodaj(Urzadzenie nowe)
    {
        _urzadzenia.Add(nowe);
        ZapiszDoPliku();
    }

    // Wyszukiwanie po ID z uzyciem parametru wyjsciowego out (wymaganie W7)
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

    // Wlasny algorytm (wymaganie W6): Sortowanie babelkowe wg kosztu zakupu - zlozonosc O(n^2)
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

    // Wlasny algorytm statystyczny O(n) zwracajacy krotke (wymagania W6 oraz W7)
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

    // Agregacja kosztow sprzetu z wykorzystaniem slownika Dictionary (wymaganie W5)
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

    // Odczyt bazy urzadzen z pliku CSV przy starcie programu (wymagania W9, W10)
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

    // Trwaly zapis wszystkich urzadzen w formacie CSV z uzyciem InvariantCulture (wymaganie W10)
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

    // Odlozenie zdarzenia na stos najnowszych incydentow i dopisanie do pliku awarie.log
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
}
