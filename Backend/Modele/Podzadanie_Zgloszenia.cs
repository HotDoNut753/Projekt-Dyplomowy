using System.ComponentModel.DataAnnotations;

namespace SystemCRM.Api.Modele;

public class Podzadanie_Zgloszenia
{
    public int Id { get; set; }

    public int Zgloszenie_Serwisowe_Id { get; set; }

    public Zgloszenie_Serwisowe? Zgloszenie_Serwisowe { get; set; }

    public int Autor_Id { get; set; }

    public Uzytkownik? Autor { get; set; }

    [Required(ErrorMessage = "Treść podzadania jest wymagana.")]
    [StringLength(300, MinimumLength = 3, ErrorMessage = "Podzadanie powinno mieć od 3 do 300 znaków.")]
    public string Tresc { get; set; } = "";

    public bool Czy_Ukonczone { get; set; }

    public DateTime Data_Utworzenia { get; set; } = DateTime.Now;

    public DateTime? Data_Ukonczenia { get; set; }
}
