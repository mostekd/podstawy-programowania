namespace NMS_Monitor;

// Typ wyliczeniowy okreslajacy kategorie sprzetu w sieci
public enum KategoriaUrzadzenia
{
    Siec = 1,
    Serwer = 2,
    CCTV = 3
}

// Typ wyliczeniowy okreslajacy aktualny stan dostepnosci urzadzenia
public enum StatusUrzadzenia
{
    Nieznany = 0,
    Online = 1,
    WysokiPing = 2,
    Offline = 3
}

// Klasa bazowa (abstrakcyjna) dla elementow monitorowanych w sieci
public abstract class ElementSieci
{
    private int _id;
    private string _nazwa = "";
    private string _adresIp = "";

    public int Id
    {
        get { return _id; }
        set { if (value > 0) _id = value; }
    }

    public string Nazwa
    {
        get { return _nazwa; }
        set { if (!string.IsNullOrWhiteSpace(value)) _nazwa = value.Trim(); }
    }

    public string AdresIp
    {
        get { return _adresIp; }
        set { if (!string.IsNullOrWhiteSpace(value)) _adresIp = value.Trim(); }
    }

    protected ElementSieci(int id, string nazwa, string adresIp)
    {
        Id = id;
        Nazwa = nazwa;
        AdresIp = adresIp;
    }

    // Metoda wirtualna nadpisywana w klasie pochodnej (polimorfizm)
    public virtual string PobierzOpis()
    {
        return $"{Nazwa} ({AdresIp})";
    }
}

// Klasa reprezentujaca pojedyncze urzadzenie sieciowe lub CCTV
public class Urzadzenie : ElementSieci
{
    public const int MinProgSlaMs = 1;
    public const int MaxProgSlaMs = 5000;
    public const decimal MaxKosztZakupu = 1000000m;

    private KategoriaUrzadzenia _kategoria;
    private int _progSlaMs;
    private decimal _kosztZakupu;
    private StatusUrzadzenia _ostatniStatus;
    private int _ostatniPingMs;

    public KategoriaUrzadzenia Kategoria
    {
        get { return _kategoria; }
        set { _kategoria = value; }
    }

    public int ProgSlaMs
    {
        get { return _progSlaMs; }
        set { if (value >= MinProgSlaMs && value <= MaxProgSlaMs) _progSlaMs = value; }
    }

    public decimal KosztZakupu
    {
        get { return _kosztZakupu; }
        set { if (value >= 0 && value <= MaxKosztZakupu) _kosztZakupu = value; }
    }

    public StatusUrzadzenia OstatniStatus
    {
        get { return _ostatniStatus; }
        set { _ostatniStatus = value; }
    }

    public int OstatniPingMs
    {
        get { return _ostatniPingMs; }
        set { _ostatniPingMs = value; }
    }

    public Urzadzenie(int id, string nazwa, string adresIp, KategoriaUrzadzenia kategoria, int progSlaMs, decimal kosztZakupu)
        : base(id, nazwa, adresIp)
    {
        Kategoria = kategoria;
        ProgSlaMs = progSlaMs;
        KosztZakupu = kosztZakupu;
        OstatniStatus = StatusUrzadzenia.Nieznany;
        OstatniPingMs = -1;
    }

    public override string PobierzOpis()
    {
        return $"[ID:{Id}] {Nazwa} | Kat: {Kategoria} | IP: {AdresIp} | SLA: {ProgSlaMs} ms | Koszt: {KosztZakupu:F2} PLN";
    }

    // Wyrazenie switch zamieniajace enum na czytelny napis w tabeli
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
}

// Drugi rodzaj obiektu w dziedzinie programu: zarejestrowany incydent (awaria lub powrot do pracy)
public class Incydent
{
    private DateTime _dataZdarzenia;
    private string _nazwaUrzadzenia;
    private string _adresIp;
    private string _typZdarzenia;
    private string _szczegoly;

    public DateTime DataZdarzenia { get { return _dataZdarzenia; } }
    public string NazwaUrzadzenia { get { return _nazwaUrzadzenia; } }
    public string AdresIp { get { return _adresIp; } }
    public string TypZdarzenia { get { return _typZdarzenia; } }
    public string Szczegoly { get { return _szczegoly; } }

    public Incydent(DateTime dataZdarzenia, string nazwaUrzadzenia, string adresIp, string typZdarzenia, string szczegoly)
    {
        _dataZdarzenia = dataZdarzenia;
        _nazwaUrzadzenia = nazwaUrzadzenia;
        _adresIp = adresIp;
        _typZdarzenia = typZdarzenia;
        _szczegoly = szczegoly;
    }

    public string FormatujWpisLogu()
    {
        return $"[{_dataZdarzenia:yyyy-MM-dd HH:mm:ss}] {_typZdarzenia} | {_nazwaUrzadzenia} ({_adresIp}) - {_szczegoly}";
    }
}
