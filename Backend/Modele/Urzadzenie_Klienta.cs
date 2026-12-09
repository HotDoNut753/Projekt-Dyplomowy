namespace SystemCRM.Api.Modele;

public class Urzadzenie_Klienta
{
    public int Id { get; set; }

    public int Wlasciciel_Id { get; set; }

    public Uzytkownik? Wlasciciel { get; set; }

    public string Nazwa { get; set; } = "";

    public Typ_Urzadzenia Typ { get; set; } = Typ_Urzadzenia.Komputer;

    public string? Producent { get; set; }

    public string? Model { get; set; }

    public string? Numer_Seryjny { get; set; }

    public DateTime? Data_Zakupu { get; set; }

    public string? Uwagi { get; set; }

    public DateTime Data_Dodania { get; set; } = DateTime.Now;

    public ICollection<Zgloszenie_Serwisowe> Zgloszenia { get; set; } = new List<Zgloszenie_Serwisowe>();
}

public enum Typ_Urzadzenia
{
    Komputer = 1,
    Laptop = 2,
    Drukarka = 3,
    Telefon = 4,
    Siec = 5,
    Inne = 6
}
