using Microsoft.EntityFrameworkCore;
using SystemCRM.Api.Modele;
using SystemCRM.Api.Uslugi;

namespace SystemCRM.Api.Dane;

public static class Inicjalizator_Bazy
{
    public static async Task Uruchom(IServiceProvider Dostawca_Uslug)
    {
        using var Zakres = Dostawca_Uslug.CreateScope();
        var Baza = Zakres.ServiceProvider.GetRequiredService<Kontekst_Bazy>();
        var Hasla = Zakres.ServiceProvider.GetRequiredService<IHashowanie_Hasla>();

        await Baza.Database.EnsureCreatedAsync();
        await Uzupelnij_Schemat(Baza);

        if (!Baza.Uzytkownicy.Any())
        {
            await Dodaj_Dane_Startowe(Baza, Hasla);
        }

        await Dodaj_Urzadzenia_Startowe(Baza);
    }

    private static async Task Uzupelnij_Schemat(Kontekst_Bazy Baza)
    {
        await Baza.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS PodzadaniaZgloszen (
                Id INTEGER NOT NULL CONSTRAINT PK_PodzadaniaZgloszen PRIMARY KEY AUTOINCREMENT,
                ZgloszenieSerwisoweId INTEGER NOT NULL,
                AutorId INTEGER NOT NULL,
                Tresc TEXT NOT NULL,
                CzyUkonczone INTEGER NOT NULL,
                DataUtworzenia TEXT NOT NULL,
                DataUkonczenia TEXT NULL,
                CONSTRAINT FK_Podzadania_Zgloszenie FOREIGN KEY (ZgloszenieSerwisoweId)
                    REFERENCES ZgloszeniaSerwisowe (Id) ON DELETE CASCADE,
                CONSTRAINT FK_Podzadania_Autor FOREIGN KEY (AutorId)
                    REFERENCES Uzytkownicy (Id) ON DELETE RESTRICT
            );
            """);

        await Baza.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS UrzadzeniaKlientow (
                Id INTEGER NOT NULL CONSTRAINT PK_UrzadzeniaKlientow PRIMARY KEY AUTOINCREMENT,
                WlascicielId INTEGER NOT NULL,
                Nazwa TEXT NOT NULL,
                Typ INTEGER NOT NULL,
                Producent TEXT NULL,
                Model TEXT NULL,
                NumerSeryjny TEXT NULL,
                DataZakupu TEXT NULL,
                Uwagi TEXT NULL,
                DataDodania TEXT NOT NULL,
                CONSTRAINT FK_UrzadzeniaKlientow_Wlasciciel FOREIGN KEY (WlascicielId)
                    REFERENCES Uzytkownicy (Id) ON DELETE CASCADE
            );
            """);

        await Dodaj_Kolumne(Baza, "ZgloszeniaSerwisowe", "PlanowanyPoczatek", "TEXT NULL");
        await Dodaj_Kolumne(Baza, "ZgloszeniaSerwisowe", "PlanowaneZakonczenie", "TEXT NULL");
        await Dodaj_Kolumne(Baza, "ZgloszeniaSerwisowe", "UrzadzenieId", "INTEGER NULL REFERENCES UrzadzeniaKlientow (Id) ON DELETE SET NULL");
        await Dodaj_Kolumne(Baza, "Uzytkownicy", "Imie", "TEXT NULL");
        await Dodaj_Kolumne(Baza, "Uzytkownicy", "Nazwisko", "TEXT NULL");
        await Dodaj_Kolumne(Baza, "Uzytkownicy", "Telefon", "TEXT NULL");
        await Dodaj_Kolumne(Baza, "Uzytkownicy", "Opis", "TEXT NULL");
        await Dodaj_Kolumne(Baza, "Uzytkownicy", "GoogleId", "TEXT NULL");
    }

    private static async Task Dodaj_Kolumne(Kontekst_Bazy Baza, string Tabela, string Kolumna, string Definicja)
    {
        var Polaczenie = Baza.Database.GetDbConnection();
        await Polaczenie.OpenAsync();

        try
        {
            var Istnieje = false;
            await using (var Polecenie = Polaczenie.CreateCommand())
            {
                Polecenie.CommandText = $"PRAGMA table_info('{Tabela}');";
                await using var Czytnik = await Polecenie.ExecuteReaderAsync();
                while (await Czytnik.ReadAsync())
                {
                    if (string.Equals(Czytnik.GetString(1), Kolumna, StringComparison.OrdinalIgnoreCase))
                    {
                        Istnieje = true;
                        break;
                    }
                }
            }

            if (!Istnieje)
            {
                await using var Polecenie = Polaczenie.CreateCommand();
                Polecenie.CommandText = $"ALTER TABLE {Tabela} ADD COLUMN {Kolumna} {Definicja};";
                await Polecenie.ExecuteNonQueryAsync();
            }
        }
        finally
        {
            await Polaczenie.CloseAsync();
        }
    }

    private static async Task Dodaj_Dane_Startowe(Kontekst_Bazy Baza, IHashowanie_Hasla Hasla)
    {
        var Klient = new Uzytkownik
        {
            Nazwa_Uzytkownika = "jan",
            Email = "jan@example.com",
            Imie = "Jan",
            Nazwisko = "Kowalski",
            Telefon = "600 100 200",
            Skrot_Hasla = Hasla.Utworz_Skrot("Start123"),
            Rola = Rola_Uzytkownika.Klient,
            Data_Utworzenia = DateTime.Now.AddDays(-25)
        };

        var Serwisant = new Uzytkownik
        {
            Nazwa_Uzytkownika = "adam",
            Email = "adam@example.com",
            Imie = "Adam",
            Nazwisko = "Nowak",
            Skrot_Hasla = Hasla.Utworz_Skrot("Start123"),
            Rola = Rola_Uzytkownika.Serwisant,
            Data_Utworzenia = DateTime.Now.AddDays(-24)
        };

        var Administrator = new Uzytkownik
        {
            Nazwa_Uzytkownika = "admin",
            Email = "admin@example.com",
            Skrot_Hasla = Hasla.Utworz_Skrot("admin123"),
            Rola = Rola_Uzytkownika.Administrator,
            Data_Utworzenia = DateTime.Now.AddDays(-23)
        };

        Baza.Uzytkownicy.AddRange(Klient, Serwisant, Administrator);
        await Baza.SaveChangesAsync();

        var Zgloszenie_Drukarki = new Zgloszenie_Serwisowe
        {
            Uzytkownik_Id = Klient.Id,
            Serwisant_Id = Serwisant.Id,
            Tytul = "Drukarka w sekretariacie nie drukuje",
            Opis = "Po wysłaniu dokumentu zadanie zostaje w kolejce i nie pojawia się żaden komunikat na drukarce.",
            Priorytet = Priorytet_Zgloszenia.Wysoki,
            Status = Status_Zgloszenia.W_Realizacji,
            Data_Utworzenia = DateTime.Now.AddDays(-3),
            Data_Aktualizacji = DateTime.Now.AddDays(-2),
            Planowany_Poczatek = DateTime.Today.AddDays(1).AddHours(9),
            Planowane_Zakonczenie = DateTime.Today.AddDays(1).AddHours(11)
        };

        var Zgloszenie_Internetu = new Zgloszenie_Serwisowe
        {
            Uzytkownik_Id = Klient.Id,
            Tytul = "Problem z dostępem do internetu",
            Opis = "Komputer łączy się z Wi-Fi, ale strony internetowe nie odpowiadają.",
            Priorytet = Priorytet_Zgloszenia.Normalny,
            Status = Status_Zgloszenia.Otwarte,
            Data_Utworzenia = DateTime.Now.AddDays(-1)
        };

        Baza.Zgloszenia_Serwisowe.AddRange(Zgloszenie_Drukarki, Zgloszenie_Internetu);
        await Baza.SaveChangesAsync();

        Baza.Komentarze_Zgloszen.AddRange(
            new Komentarz_Zgloszenia
            {
                Zgloszenie_Serwisowe_Id = Zgloszenie_Drukarki.Id,
                Uzytkownik_Id = Klient.Id,
                Tresc = "Problem występuje od rana, po aktualizacji systemu.",
                Data_Utworzenia = DateTime.Now.AddDays(-3).AddHours(1)
            },
            new Komentarz_Zgloszenia
            {
                Zgloszenie_Serwisowe_Id = Zgloszenie_Drukarki.Id,
                Uzytkownik_Id = Serwisant.Id,
                Tresc = "Sprawdzę sterowniki oraz kolejkę wydruku.",
                Data_Utworzenia = DateTime.Now.AddDays(-2)
            });

        await Baza.SaveChangesAsync();
    }

    private static async Task Dodaj_Urzadzenia_Startowe(Kontekst_Bazy Baza)
    {
        if (await Baza.Urzadzenia_Klientow.AnyAsync())
        {
            return;
        }

        var Klient = await Baza.Uzytkownicy.FirstOrDefaultAsync(Uzytkownik => Uzytkownik.Nazwa_Uzytkownika == "jan");
        if (Klient is null)
        {
            return;
        }

        Baza.Urzadzenia_Klientow.AddRange(
            new Urzadzenie_Klienta
            {
                Wlasciciel_Id = Klient.Id,
                Nazwa = "Drukarka w sekretariacie",
                Typ = Typ_Urzadzenia.Drukarka,
                Producent = "Brother",
                Model = "HL-L2350DW",
                Numer_Seryjny = "E78412K9N",
                Data_Zakupu = new DateTime(2023, 3, 14)
            },
            new Urzadzenie_Klienta
            {
                Wlasciciel_Id = Klient.Id,
                Nazwa = "Laptop służbowy",
                Typ = Typ_Urzadzenia.Laptop,
                Producent = "Lenovo",
                Model = "ThinkPad E14",
                Numer_Seryjny = "PF3KX21B",
                Data_Zakupu = new DateTime(2024, 9, 2),
                Uwagi = "Na gwarancji do września 2027."
            });

        await Baza.SaveChangesAsync();
    }
}
