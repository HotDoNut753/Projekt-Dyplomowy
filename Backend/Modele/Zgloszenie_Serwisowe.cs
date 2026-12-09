namespace SystemCRM.Api.Modele;

public class Zgloszenie_Serwisowe
{
    public int Id { get; set; }

    public int Uzytkownik_Id { get; set; }

    public Uzytkownik? Uzytkownik { get; set; }

    public int? Serwisant_Id { get; set; }

    public Uzytkownik? Serwisant { get; set; }

    public int? Urzadzenie_Id { get; set; }

    public Urzadzenie_Klienta? Urzadzenie { get; set; }

    public string Tytul { get; set; } = "";

    public string Opis { get; set; } = "";

    public Status_Zgloszenia Status { get; set; } = Status_Zgloszenia.Otwarte;

    public Priorytet_Zgloszenia Priorytet { get; set; } = Priorytet_Zgloszenia.Normalny;

    public DateTime Data_Utworzenia { get; set; } = DateTime.Now;

    public DateTime? Data_Aktualizacji { get; set; }

    public DateTime? Planowany_Poczatek { get; set; }

    public DateTime? Planowane_Zakonczenie { get; set; }

    public ICollection<Komentarz_Zgloszenia> Komentarze { get; set; } = new List<Komentarz_Zgloszenia>();

    public ICollection<Zalacznik_Zgloszenia> Zalaczniki { get; set; } = new List<Zalacznik_Zgloszenia>();

    public ICollection<Podzadanie_Zgloszenia> Podzadania { get; set; } = new List<Podzadanie_Zgloszenia>();
}
