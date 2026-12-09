using System.ComponentModel.DataAnnotations;

namespace SystemCRM.Api.Modele;

public class Komentarz_Zgloszenia
{
    public int Id { get; set; }

    public int Zgloszenie_Serwisowe_Id { get; set; }

    public Zgloszenie_Serwisowe? Zgloszenie_Serwisowe { get; set; }

    public int Uzytkownik_Id { get; set; }

    public Uzytkownik? Uzytkownik { get; set; }

    [Required(ErrorMessage = "Treść komentarza jest wymagana.")]
    [StringLength(2000, MinimumLength = 2, ErrorMessage = "Komentarz powinien mieć od 2 do 2000 znaków.")]
    public string Tresc { get; set; } = "";

    public DateTime Data_Utworzenia { get; set; } = DateTime.Now;
}
