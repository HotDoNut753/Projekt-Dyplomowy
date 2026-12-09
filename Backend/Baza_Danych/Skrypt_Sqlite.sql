PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS Uzytkownicy (
    Id INTEGER NOT NULL CONSTRAINT PK_Uzytkownicy PRIMARY KEY AUTOINCREMENT,
    NazwaUzytkownika TEXT NOT NULL,
    SkrotHasla TEXT NOT NULL,
    Email TEXT NOT NULL,
    Rola INTEGER NOT NULL,
    DataUtworzenia TEXT NOT NULL,
    CzyAktywny INTEGER NOT NULL
);

CREATE UNIQUE INDEX IF NOT EXISTS IX_Uzytkownicy_NazwaUzytkownika
    ON Uzytkownicy (NazwaUzytkownika);

CREATE UNIQUE INDEX IF NOT EXISTS IX_Uzytkownicy_Email
    ON Uzytkownicy (Email);

CREATE TABLE IF NOT EXISTS ZgloszeniaSerwisowe (
    Id INTEGER NOT NULL CONSTRAINT PK_ZgloszeniaSerwisowe PRIMARY KEY AUTOINCREMENT,
    UzytkownikId INTEGER NOT NULL,
    SerwisantId INTEGER NULL,
    Tytul TEXT NOT NULL,
    Opis TEXT NOT NULL,
    Status INTEGER NOT NULL,
    Priorytet INTEGER NOT NULL,
    DataUtworzenia TEXT NOT NULL,
    DataAktualizacji TEXT NULL,
    CONSTRAINT FK_Zgloszenia_Uzytkownik FOREIGN KEY (UzytkownikId)
        REFERENCES Uzytkownicy (Id) ON DELETE RESTRICT,
    CONSTRAINT FK_Zgloszenia_Serwisant FOREIGN KEY (SerwisantId)
        REFERENCES Uzytkownicy (Id) ON DELETE SET NULL
);

CREATE INDEX IF NOT EXISTS IX_ZgloszeniaSerwisowe_UzytkownikId
    ON ZgloszeniaSerwisowe (UzytkownikId);

CREATE INDEX IF NOT EXISTS IX_ZgloszeniaSerwisowe_SerwisantId
    ON ZgloszeniaSerwisowe (SerwisantId);

CREATE TABLE IF NOT EXISTS KomentarzeZgloszen (
    Id INTEGER NOT NULL CONSTRAINT PK_KomentarzeZgloszen PRIMARY KEY AUTOINCREMENT,
    ZgloszenieSerwisoweId INTEGER NOT NULL,
    UzytkownikId INTEGER NOT NULL,
    Tresc TEXT NOT NULL,
    DataUtworzenia TEXT NOT NULL,
    CONSTRAINT FK_Komentarze_Zgloszenie FOREIGN KEY (ZgloszenieSerwisoweId)
        REFERENCES ZgloszeniaSerwisowe (Id) ON DELETE CASCADE,
    CONSTRAINT FK_Komentarze_Uzytkownik FOREIGN KEY (UzytkownikId)
        REFERENCES Uzytkownicy (Id) ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS ZalacznikiZgloszen (
    Id INTEGER NOT NULL CONSTRAINT PK_ZalacznikiZgloszen PRIMARY KEY AUTOINCREMENT,
    ZgloszenieSerwisoweId INTEGER NOT NULL,
    NazwaOryginalna TEXT NOT NULL,
    NazwaPliku TEXT NOT NULL,
    SciezkaPliku TEXT NOT NULL,
    TypMime TEXT NOT NULL,
    RozmiarBajtow INTEGER NOT NULL,
    DataDodania TEXT NOT NULL,
    CONSTRAINT FK_Zalaczniki_Zgloszenie FOREIGN KEY (ZgloszenieSerwisoweId)
        REFERENCES ZgloszeniaSerwisowe (Id) ON DELETE CASCADE
);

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

INSERT OR IGNORE INTO Uzytkownicy
    (Id, NazwaUzytkownika, SkrotHasla, Email, Rola, DataUtworzenia, CzyAktywny)
VALUES
    (1, 'jan', '2E0E339C8D5F9772C21A9111E1269EC004E9D93FA9CDDE48C654B59033F20BB5', 'jan@example.com', 1, datetime('now'), 1),
    (2, 'adam', 'C11B4302B721FD1D0A8F910470F82E009DC0B93C4894F9F6FE473B8DAA3E1152', 'adam@example.com', 2, datetime('now'), 1),
    (3, 'admin', '240BE518FABD2724DDB6F04EEB1DA5967448D7E831C08C8FA822809F74C720A9', 'admin@example.com', 3, datetime('now'), 1);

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
