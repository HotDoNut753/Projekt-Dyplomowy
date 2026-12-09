using Microsoft.EntityFrameworkCore;
using SystemCRM.Api.Modele;

namespace SystemCRM.Api.Dane;

public class Kontekst_Bazy : DbContext
{
    public Kontekst_Bazy(DbContextOptions<Kontekst_Bazy> Opcje) : base(Opcje)
    {
    }

    public DbSet<Uzytkownik> Uzytkownicy => Set<Uzytkownik>();

    public DbSet<Zgloszenie_Serwisowe> Zgloszenia_Serwisowe => Set<Zgloszenie_Serwisowe>();

    public DbSet<Komentarz_Zgloszenia> Komentarze_Zgloszen => Set<Komentarz_Zgloszenia>();

    public DbSet<Zalacznik_Zgloszenia> Zalaczniki_Zgloszen => Set<Zalacznik_Zgloszenia>();

    public DbSet<Podzadanie_Zgloszenia> Podzadania_Zgloszen => Set<Podzadanie_Zgloszenia>();

    public DbSet<Urzadzenie_Klienta> Urzadzenia_Klientow => Set<Urzadzenie_Klienta>();

    protected override void OnModelCreating(ModelBuilder Konstruktor_Modelu)
    {
        base.OnModelCreating(Konstruktor_Modelu);

        Konstruktor_Modelu.Entity<Uzytkownik>(Encja =>
        {
            Encja.ToTable("Uzytkownicy");
            Encja.HasIndex(Uzytkownik => Uzytkownik.Nazwa_Uzytkownika).IsUnique().HasDatabaseName("IX_Uzytkownicy_NazwaUzytkownika");
            Encja.HasIndex(Uzytkownik => Uzytkownik.Email).IsUnique().HasDatabaseName("IX_Uzytkownicy_Email");
            Encja.Property(Uzytkownik => Uzytkownik.Nazwa_Uzytkownika).HasMaxLength(50);
            Encja.Property(Uzytkownik => Uzytkownik.Email).HasMaxLength(120);
            Encja.Property(Uzytkownik => Uzytkownik.Skrot_Hasla).HasMaxLength(128);
            Encja.Property(Uzytkownik => Uzytkownik.Imie).HasMaxLength(60);
            Encja.Property(Uzytkownik => Uzytkownik.Nazwisko).HasMaxLength(80);
            Encja.Property(Uzytkownik => Uzytkownik.Telefon).HasMaxLength(30);
            Encja.Property(Uzytkownik => Uzytkownik.Opis).HasMaxLength(1000);
            Encja.Property(Uzytkownik => Uzytkownik.Google_Id).HasMaxLength(100);
        });

        Konstruktor_Modelu.Entity<Zgloszenie_Serwisowe>(Encja =>
        {
            Encja.ToTable("ZgloszeniaSerwisowe");
            Encja.Property(Zgloszenie => Zgloszenie.Tytul).HasMaxLength(200);
            Encja.Property(Zgloszenie => Zgloszenie.Opis).HasMaxLength(4000);

            Encja.HasOne(Zgloszenie => Zgloszenie.Uzytkownik)
                .WithMany(Uzytkownik => Uzytkownik.Zgloszenia)
                .HasForeignKey(Zgloszenie => Zgloszenie.Uzytkownik_Id)
                .OnDelete(DeleteBehavior.Restrict);

            Encja.HasOne(Zgloszenie => Zgloszenie.Serwisant)
                .WithMany(Uzytkownik => Uzytkownik.Przydzielone_Zgloszenia)
                .HasForeignKey(Zgloszenie => Zgloszenie.Serwisant_Id)
                .OnDelete(DeleteBehavior.SetNull);

            Encja.HasOne(Zgloszenie => Zgloszenie.Urzadzenie)
                .WithMany(Urzadzenie => Urzadzenie.Zgloszenia)
                .HasForeignKey(Zgloszenie => Zgloszenie.Urzadzenie_Id)
                .OnDelete(DeleteBehavior.SetNull);
        });

        Konstruktor_Modelu.Entity<Urzadzenie_Klienta>(Encja =>
        {
            Encja.ToTable("UrzadzeniaKlientow");
            Encja.Property(Urzadzenie => Urzadzenie.Nazwa).HasMaxLength(120);
            Encja.Property(Urzadzenie => Urzadzenie.Producent).HasMaxLength(80);
            Encja.Property(Urzadzenie => Urzadzenie.Model).HasMaxLength(80);
            Encja.Property(Urzadzenie => Urzadzenie.Numer_Seryjny).HasMaxLength(80);
            Encja.Property(Urzadzenie => Urzadzenie.Uwagi).HasMaxLength(1000);

            Encja.HasOne(Urzadzenie => Urzadzenie.Wlasciciel)
                .WithMany(Uzytkownik => Uzytkownik.Urzadzenia)
                .HasForeignKey(Urzadzenie => Urzadzenie.Wlasciciel_Id)
                .OnDelete(DeleteBehavior.Cascade);
        });

        Konstruktor_Modelu.Entity<Komentarz_Zgloszenia>(Encja =>
        {
            Encja.ToTable("KomentarzeZgloszen");
            Encja.Property(Komentarz => Komentarz.Tresc).HasMaxLength(2000);

            Encja.HasOne(Komentarz => Komentarz.Zgloszenie_Serwisowe)
                .WithMany(Zgloszenie => Zgloszenie.Komentarze)
                .HasForeignKey(Komentarz => Komentarz.Zgloszenie_Serwisowe_Id)
                .OnDelete(DeleteBehavior.Cascade);

            Encja.HasOne(Komentarz => Komentarz.Uzytkownik)
                .WithMany(Uzytkownik => Uzytkownik.Komentarze)
                .HasForeignKey(Komentarz => Komentarz.Uzytkownik_Id)
                .OnDelete(DeleteBehavior.Restrict);
        });

        Konstruktor_Modelu.Entity<Zalacznik_Zgloszenia>(Encja =>
        {
            Encja.ToTable("ZalacznikiZgloszen");
            Encja.Property(Zalacznik => Zalacznik.Nazwa_Oryginalna).HasMaxLength(255);
            Encja.Property(Zalacznik => Zalacznik.Nazwa_Pliku).HasMaxLength(255);
            Encja.Property(Zalacznik => Zalacznik.Sciezka_Pliku).HasMaxLength(500);
            Encja.Property(Zalacznik => Zalacznik.Typ_Mime).HasMaxLength(120);

            Encja.HasOne(Zalacznik => Zalacznik.Zgloszenie_Serwisowe)
                .WithMany(Zgloszenie => Zgloszenie.Zalaczniki)
                .HasForeignKey(Zalacznik => Zalacznik.Zgloszenie_Serwisowe_Id)
                .OnDelete(DeleteBehavior.Cascade);
        });

        Konstruktor_Modelu.Entity<Podzadanie_Zgloszenia>(Encja =>
        {
            Encja.ToTable("PodzadaniaZgloszen");
            Encja.Property(Podzadanie => Podzadanie.Tresc).HasMaxLength(300);

            Encja.HasOne(Podzadanie => Podzadanie.Zgloszenie_Serwisowe)
                .WithMany(Zgloszenie => Zgloszenie.Podzadania)
                .HasForeignKey(Podzadanie => Podzadanie.Zgloszenie_Serwisowe_Id)
                .OnDelete(DeleteBehavior.Cascade);

            Encja.HasOne(Podzadanie => Podzadanie.Autor)
                .WithMany(Uzytkownik => Uzytkownik.Podzadania)
                .HasForeignKey(Podzadanie => Podzadanie.Autor_Id)
                .OnDelete(DeleteBehavior.Restrict);
        });

        foreach (var Encja in Konstruktor_Modelu.Model.GetEntityTypes())
        {
            foreach (var Wlasciwosc in Encja.GetProperties())
            {
                Wlasciwosc.SetColumnName(Wlasciwosc.Name.Replace("_", ""));
            }
        }
    }
}
