using System.ComponentModel.DataAnnotations;

namespace SystemCRM.Api.Modele;

public class Zalacznik_Zgloszenia
{
    public int Id { get; set; }

    public int Zgloszenie_Serwisowe_Id { get; set; }

    public Zgloszenie_Serwisowe? Zgloszenie_Serwisowe { get; set; }

    [Required]
    [StringLength(255)]
    public string Nazwa_Oryginalna { get; set; } = "";

    [Required]
    [StringLength(255)]
    public string Nazwa_Pliku { get; set; } = "";

    [Required]
    [StringLength(500)]
    public string Sciezka_Pliku { get; set; } = "";

    [StringLength(120)]
    public string Typ_Mime { get; set; } = "";

    public long Rozmiar_Bajtow { get; set; }

    public DateTime Data_Dodania { get; set; } = DateTime.Now;
}
