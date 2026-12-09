namespace SystemCRM.Api.Modele;

public class Uzytkownik
{
    public int Id { get; set; }

    public string Nazwa_Uzytkownika { get; set; } = "";

    public string Skrot_Hasla { get; set; } = "";

    public string Email { get; set; } = "";

    public Rola_Uzytkownika Rola { get; set; } = Rola_Uzytkownika.Klient;

    public DateTime Data_Utworzenia { get; set; } = DateTime.Now;

    public bool Czy_Aktywny { get; set; } = true;

    public string? Imie { get; set; }

    public string? Nazwisko { get; set; }

    public string? Telefon { get; set; }

    public string? Opis { get; set; }

    public string? Google_Id { get; set; }

    public ICollection<Zgloszenie_Serwisowe> Zgloszenia { get; set; } = new List<Zgloszenie_Serwisowe>();

    public ICollection<Zgloszenie_Serwisowe> Przydzielone_Zgloszenia { get; set; } = new List<Zgloszenie_Serwisowe>();

    public ICollection<Komentarz_Zgloszenia> Komentarze { get; set; } = new List<Komentarz_Zgloszenia>();

    public ICollection<Podzadanie_Zgloszenia> Podzadania { get; set; } = new List<Podzadanie_Zgloszenia>();

    public ICollection<Urzadzenie_Klienta> Urzadzenia { get; set; } = new List<Urzadzenie_Klienta>();
}
